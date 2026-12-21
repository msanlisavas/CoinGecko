using System.IO;
using System.Net.WebSockets;
using System.Text;
using System.Text.Json;
using CoinGecko.Api.WebSockets.Internal;
using CoinGecko.Api.WebSockets.Protocol;
using CoinGecko.Api.WebSockets.Ticks;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;

namespace CoinGecko.Api.WebSockets;

/// <summary>Concrete streaming client for CoinGecko's WebSocket API (beta).</summary>
public sealed partial class CoinGeckoStream : ICoinGeckoStream
{
    // ── Channel names ────────────────────────────────────────────────────────
    private const string C1Channel = "CGSimplePrice";
    private const string G1Channel = "OnchainSimpleTokenPrice";
    private const string G2Channel = "OnchainTrade";
    private const string G3Channel = "OnchainOHLCV";
    private const string G4Channel = "OnchainNewToken";
    private const string G5Channel = "OnchainPoolStats";

    private static readonly string[] AllNewTokenEvents =
    [
        OnchainNewTokenEventTypes.LaunchpadNew, OnchainNewTokenEventTypes.LaunchpadGraduated, OnchainNewTokenEventTypes.DexNew,
    ];

    // ── Fields ───────────────────────────────────────────────────────────────
    private readonly CoinGeckoStreamOptions _opts;
    private readonly ILogger _logger;
    private readonly ChannelDispatcher<CoinPriceTick> _c1 = new();
    private readonly ChannelDispatcher<OnchainTokenPriceTick> _g1 = new();
    private readonly ChannelDispatcher<DexTrade> _g2 = new();
    private readonly ChannelDispatcher<OnchainOhlcvCandle> _g3 = new();
    private readonly ChannelDispatcher<OnchainNewToken> _g4 = new();
    private readonly ChannelDispatcher<OnchainPoolStats> _g5 = new();
    private readonly Dictionary<string, List<ChannelSubscription>> _activeSubs = new();
    private readonly SemaphoreSlim _sendLock = new(1, 1);
    private readonly SemaphoreSlim _stateLock = new(1, 1);
    private ClientWebSocket? _ws;
    private CancellationTokenSource? _receiveCts;
    private Task? _receiveLoop;
    private DateTimeOffset _lastMessageAt;
    private Timer? _heartbeatTimer;
    private int _reconnectAttempts;
    private int _reconnecting;
    private bool _disposed;

    // ── Public API ───────────────────────────────────────────────────────────

    /// <summary>Current lifecycle state.</summary>
    public StreamState State { get; private set; } = StreamState.Disconnected;

    /// <summary>Last exception that caused a transition away from <see cref="StreamState.Connected"/>, or <c>null</c> if healthy.</summary>
    public Exception? LastException { get; private set; }

    /// <summary>Number of consecutive reconnect attempts since the last successful connection, or zero when healthy.</summary>
    public int ReconnectAttempts => _reconnectAttempts;

    /// <summary>Raised on every state transition.</summary>
    public event EventHandler<StreamStateChangedEventArgs>? StateChanged;

    /// <summary>Initialise a new stream client.</summary>
    /// <param name="options">Connection options.</param>
    /// <param name="logger">Optional logger; falls back to <see cref="NullLogger{T}"/> when <c>null</c>.</param>
    public CoinGeckoStream(CoinGeckoStreamOptions options, ILogger<CoinGeckoStream>? logger = null)
    {
        _opts = options ?? throw new ArgumentNullException(nameof(options));
        _logger = logger ?? NullLogger<CoinGeckoStream>.Instance;
    }

    // ── Connect / Disconnect ─────────────────────────────────────────────────

    /// <summary>Open the WebSocket and enter <see cref="StreamState.Connected"/>.</summary>
    public async Task ConnectAsync(CancellationToken ct = default)
    {
        await _stateLock.WaitAsync(ct).ConfigureAwait(false);
        try
        {
            if (State != StreamState.Disconnected && State != StreamState.Faulted)
            {
                throw new CoinGeckoStreamException(
                    $"ConnectAsync called in invalid state {State}. Only Disconnected or Faulted states allow connection.");
            }
        }
        finally
        {
            _stateLock.Release();
        }

        await TransitionToAsync(StreamState.Connecting).ConfigureAwait(false);
        await OpenAndStartReceiveLoopAsync(ct).ConfigureAwait(false);
        await TransitionToAsync(StreamState.Connected).ConfigureAwait(false);
    }

    /// <summary>Gracefully close the WebSocket. Transitions to <see cref="StreamState.Disconnected"/>.</summary>
    public async Task DisconnectAsync(CancellationToken ct = default)
    {
        StopHeartbeatTimer();

        if (_receiveCts is not null)
        {
            await _receiveCts.CancelAsync().ConfigureAwait(false);
        }

        if (_receiveLoop is not null)
        {
            try
            {
                await _receiveLoop.WaitAsync(TimeSpan.FromSeconds(3), CancellationToken.None).ConfigureAwait(false);
            }
            catch (TimeoutException)
            {
                // best-effort
            }
            catch (OperationCanceledException)
            {
                // expected
            }
        }

        if (_ws is { State: WebSocketState.Open })
        {
            try
            {
                await _ws.CloseAsync(WebSocketCloseStatus.NormalClosure, "Client disconnecting", ct).ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                Log.WsCloseException(_logger, ex);
            }
        }

        DisposeSocketSafe();
        await TransitionToAsync(StreamState.Disconnected).ConfigureAwait(false);
    }

    // ── Subscribe methods ────────────────────────────────────────────────────

    /// <summary>C1: subscribe to coin prices. Disposing the returned handle unsubscribes just this subscription.</summary>
    public Task<IAsyncDisposable> SubscribeCoinPricesAsync(
        IReadOnlyList<string> coinIds,
        IReadOnlyList<string> vsCurrencies,
        Action<CoinPriceTick> onTick,
        CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(coinIds);
        ArgumentNullException.ThrowIfNull(vsCurrencies);
        ArgumentNullException.ThrowIfNull(onTick);

        return SubscribeAsync(_c1, onTick, new ChannelSubscription(
            C1Channel,
            coinIds,
            SetJson: BuildPayload("set_tokens", ("coin_id", coinIds), ("vs_currencies", vsCurrencies)),
            BuildUnset: static ids => BuildPayload("unset_tokens", ("coin_id", ids))), ct);
    }

    /// <summary>G1: subscribe to onchain token prices. Tokens are <c>network_id:address</c> pairs.</summary>
    public Task<IAsyncDisposable> SubscribeOnchainTokenPricesAsync(
        IReadOnlyList<string> networkAndTokenAddresses,
        Action<OnchainTokenPriceTick> onTick,
        CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(networkAndTokenAddresses);
        ArgumentNullException.ThrowIfNull(onTick);

        return SubscribeAsync(_g1, onTick, new ChannelSubscription(
            G1Channel,
            networkAndTokenAddresses,
            SetJson: BuildPayload("set_tokens", ("network_id:token_addresses", networkAndTokenAddresses)),
            BuildUnset: static tokens => BuildPayload("unset_tokens", ("network_id:token_addresses", tokens))), ct);
    }

    /// <summary>G2: subscribe to DEX pool trades. Pools are <c>network_id:pool_address</c> pairs.</summary>
    public Task<IAsyncDisposable> SubscribeDexTradesAsync(
        IReadOnlyList<string> networkAndPoolAddresses,
        Action<DexTrade> onTrade,
        CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(networkAndPoolAddresses);
        ArgumentNullException.ThrowIfNull(onTrade);

        return SubscribeAsync(_g2, onTrade, PoolSubscription(G2Channel, networkAndPoolAddresses), ct);
    }

    /// <summary>G3: subscribe to DEX OHLCV candles.</summary>
    /// <param name="networkAndPoolAddresses"><c>network_id:pool_address</c> pairs.</param>
    /// <param name="interval"><c>1s</c>, <c>1m</c>, <c>5m</c>, <c>15m</c>, <c>1h</c>, <c>2h</c>, <c>4h</c>, <c>8h</c>, <c>12h</c> or <c>1d</c>.</param>
    /// <param name="token"><c>base</c> or <c>quote</c>.</param>
    /// <param name="onCandle">Called for every candle update.</param>
    /// <param name="ct">Cancellation token.</param>
    public Task<IAsyncDisposable> SubscribeDexOhlcvAsync(
        IReadOnlyList<string> networkAndPoolAddresses,
        string interval,
        string token,
        Action<OnchainOhlcvCandle> onCandle,
        CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(networkAndPoolAddresses);
        ArgumentNullException.ThrowIfNull(interval);
        ArgumentNullException.ThrowIfNull(token);
        ArgumentNullException.ThrowIfNull(onCandle);

        return SubscribeAsync(_g3, onCandle, new ChannelSubscription(
            G3Channel,
            networkAndPoolAddresses,
            SetJson: Payload("set_pools", networkAndPoolAddresses),
            BuildUnset: pools => Payload("unset_pools", pools))
        {
            Scope = $"{interval}/{token}",
        }, ct);

        string Payload(string action, IReadOnlyList<string> pools)
            => BuildPayload(action, ("network_id:pool_addresses", pools), ("interval", interval), ("token", token));
    }

    /// <summary>G4: subscribe to new tokens and launchpad graduations on the given networks (Analyst+).</summary>
    /// <param name="networkIds">Network ids to stream.</param>
    /// <param name="onToken">Called for every matching event.</param>
    /// <param name="eventTypes">Values from <see cref="OnchainNewTokenEventTypes"/>; <c>null</c> or empty for all.</param>
    /// <param name="ct">Cancellation token.</param>
    public Task<IAsyncDisposable> SubscribeNewTokensAsync(
        IReadOnlyList<string> networkIds,
        Action<OnchainNewToken> onToken,
        IReadOnlyList<string>? eventTypes = null,
        CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(networkIds);
        ArgumentNullException.ThrowIfNull(onToken);

        var networks = networkIds.ToHashSet(StringComparer.Ordinal);
        var types = (eventTypes is { Count: > 0 } ? eventTypes : AllNewTokenEvents).ToHashSet(StringComparer.Ordinal);

        // The server keeps one filter per socket, so it gets the union and each subscriber filters its own share.
        return SubscribeAsync(
            _g4,
            token =>
            {
                if (token.NetworkId is { } n && networks.Contains(n) && token.EventType is { } type && types.Contains(type))
                {
                    onToken(token);
                }
            },
            new ChannelSubscription(G4Channel, [.. networks], SetJson: null, BuildUnset: null) { EventTypes = [.. types] },
            ct);
    }

    /// <summary>G5: subscribe to rolling buy/sell statistics of DEX pools. Pools are <c>network_id:pool_address</c> pairs.</summary>
    public Task<IAsyncDisposable> SubscribePoolStatsAsync(
        IReadOnlyList<string> networkAndPoolAddresses,
        Action<OnchainPoolStats> onStats,
        CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(networkAndPoolAddresses);
        ArgumentNullException.ThrowIfNull(onStats);

        return SubscribeAsync(_g5, onStats, PoolSubscription(G5Channel, networkAndPoolAddresses), ct);
    }

    private static ChannelSubscription PoolSubscription(string channel, IReadOnlyList<string> pools)
        => new(
            channel,
            pools,
            SetJson: BuildPayload("set_pools", ("network_id:pool_addresses", pools)),
            BuildUnset: static keys => BuildPayload("unset_pools", ("network_id:pool_addresses", keys)));

    private async Task<IAsyncDisposable> SubscribeAsync<TTick>(
        ChannelDispatcher<TTick> dispatcher, Action<TTick> handler, ChannelSubscription subscription, CancellationToken ct)
    {
        ValidateConnected();
        ValidateCapacity(dispatcher);

        var subscriberId = dispatcher.Subscribe(handler);
        try
        {
            await _sendLock.WaitAsync(ct).ConfigureAwait(false);
            try
            {
                var ws = _ws ?? throw new CoinGeckoStreamException("The connection was lost while subscribing.");
                var active = ActiveSubscriptions(subscription.Channel);
                if (active.Count == 0)
                {
                    await FrameSender.SendSubscribeAsync(ws, subscription.Channel, ct).ConfigureAwait(false);
                }

                await FrameSender.SendMessageAsync(
                    ws, subscription.Channel, subscription.SetJson ?? BuildNewTokenFilter([.. active, subscription]), ct).ConfigureAwait(false);
                TrackSubscription(subscription);
            }
            finally
            {
                _sendLock.Release();
            }
        }
        catch
        {
            dispatcher.Unsubscribe(subscriberId);
            throw;
        }

        return new SubscriptionHandle(async () =>
        {
            dispatcher.Unsubscribe(subscriberId);
            await UnsubscribeAsync(subscription).ConfigureAwait(false);
        });
    }

    private async Task UnsubscribeAsync(ChannelSubscription subscription)
    {
        if (_disposed)
        {
            return;
        }

        await _sendLock.WaitAsync(CancellationToken.None).ConfigureAwait(false);
        try
        {
            UntrackSubscription(subscription);
            if (_ws is not { State: WebSocketState.Open } ws)
            {
                return;
            }

            var remaining = ActiveSubscriptions(subscription.Channel);
            if (subscription.BuildUnset is { } buildUnset)
            {
                // Keys another subscriber still needs must stay subscribed upstream.
                var orphaned = subscription.Keys
                    .Except(remaining.Where(s => s.Scope == subscription.Scope).SelectMany(static s => s.Keys))
                    .ToArray();
                if (orphaned.Length > 0)
                {
                    await FrameSender.SendMessageAsync(ws, subscription.Channel, buildUnset(orphaned), CancellationToken.None).ConfigureAwait(false);
                }
            }
            else if (remaining.Count > 0)
            {
                await FrameSender.SendMessageAsync(ws, subscription.Channel, BuildNewTokenFilter(remaining), CancellationToken.None).ConfigureAwait(false);
            }

            if (remaining.Count == 0)
            {
                await FrameSender.SendUnsubscribeAsync(ws, subscription.Channel, CancellationToken.None).ConfigureAwait(false);
            }
        }
        catch (WebSocketException ex)
        {
            // The socket died, so the server has already dropped the subscription.
            Log.WsCloseException(_logger, ex);
        }
        finally
        {
            _sendLock.Release();
        }
    }

    // ── DisposeAsync ─────────────────────────────────────────────────────────

    /// <summary>Dispose the stream, disconnecting gracefully if still connected.</summary>
    public async ValueTask DisposeAsync()
    {
        if (_disposed)
        {
            return;
        }

        _disposed = true;

        StopHeartbeatTimer();

        if (_receiveCts is not null)
        {
            await _receiveCts.CancelAsync().ConfigureAwait(false);
        }

        if (_receiveLoop is not null)
        {
            try
            {
                await _receiveLoop.WaitAsync(TimeSpan.FromSeconds(5), CancellationToken.None).ConfigureAwait(false);
            }
            catch (TimeoutException)
            {
                // best-effort
            }
            catch (OperationCanceledException)
            {
                // expected
            }
        }

        if (_ws is { State: WebSocketState.Open })
        {
            try
            {
                await _ws.CloseAsync(WebSocketCloseStatus.NormalClosure, "Disposing", CancellationToken.None).ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                Log.WsCloseException(_logger, ex);
            }
        }

        DisposeSocketSafe();
        _sendLock.Dispose();
        _stateLock.Dispose();
        _receiveCts?.Dispose();
    }

    // ── Internal: connection helpers ─────────────────────────────────────────

    private async Task OpenAndStartReceiveLoopAsync(CancellationToken ct)
    {
        _ws?.Dispose();
        _ws = new ClientWebSocket();

        if (!string.IsNullOrEmpty(_opts.ApiKey))
        {
            _ws.Options.SetRequestHeader("x-cg-pro-api-key", _opts.ApiKey);
        }

        _ws.Options.KeepAliveInterval = _opts.KeepAliveInterval;

        await _ws.ConnectAsync(_opts.BaseAddress, ct).ConfigureAwait(false);

        _receiveCts?.Dispose();
        _receiveCts = new CancellationTokenSource();
        _lastMessageAt = DateTimeOffset.UtcNow;
        _receiveLoop = Task.Run(() => ReceiveLoopAsync(_receiveCts.Token), _receiveCts.Token);
    }

    private async Task ReceiveLoopAsync(CancellationToken ct)
    {
        var buffer = new byte[_opts.ReceiveBufferSize];
        try
        {
            while (!ct.IsCancellationRequested && _ws!.State == WebSocketState.Open)
            {
                using var ms = new MemoryStream();
                WebSocketReceiveResult result;
                do
                {
                    result = await _ws.ReceiveAsync(buffer, ct).ConfigureAwait(false);
                    if (result.MessageType == WebSocketMessageType.Close)
                    {
                        throw new CoinGeckoStreamException($"The server closed the connection ({result.CloseStatus}: {result.CloseStatusDescription}).");
                    }

                    ms.Write(buffer, 0, result.Count);
                }
                while (!result.EndOfMessage);

                _lastMessageAt = DateTimeOffset.UtcNow;
                ProcessFrame(ms.GetBuffer().AsMemory(0, (int)ms.Length));
            }
        }
        catch (OperationCanceledException) when (ct.IsCancellationRequested)
        {
            // Caller cancelled — exit cleanly.
        }
        catch (Exception ex)
        {
            if (_opts.AutoReconnect)
            {
                _ = Task.Run(() => StartReconnectAsync(ex), CancellationToken.None);
            }
            else
            {
                await TransitionToAsync(StreamState.Faulted, ex).ConfigureAwait(false);
            }
        }
    }

    private void ProcessFrame(ReadOnlyMemory<byte> utf8Json)
    {
        try
        {
            using var doc = JsonDocument.Parse(utf8Json);
            var frame = doc.RootElement;
            if (frame.ValueKind != JsonValueKind.Object)
            {
                return;
            }

            // Pushes arrive as flat objects tagged with a channel code. ActionCable's {identifier, message}
            // wrapper is accepted too.
            var push = frame.TryGetProperty("message", out var message) && message.ValueKind == JsonValueKind.Object ? message : frame;
            var code = GetString(push, "ch") ?? GetString(push, "c");
            if (code is null)
            {
                ProcessControlFrame(frame);
                return;
            }

            switch (code)
            {
                case "C1":
                    _c1.Dispatch(push.Deserialize(TicksJsonContext.Default.CoinPriceTick)!);
                    break;
                case "G1":
                    _g1.Dispatch(push.Deserialize(TicksJsonContext.Default.OnchainTokenPriceTick)!);
                    break;
                case "G2":
                    _g2.Dispatch(push.Deserialize(TicksJsonContext.Default.DexTrade)!);
                    break;
                case "G3":
                    _g3.Dispatch(push.Deserialize(TicksJsonContext.Default.OnchainOhlcvCandle)!);
                    break;
                case "G4":
                    _g4.Dispatch(push.Deserialize(TicksJsonContext.Default.OnchainNewToken)!);
                    break;
                case "G5":
                    _g5.Dispatch(push.Deserialize(TicksJsonContext.Default.OnchainPoolStats)!);
                    break;
                default:
                    Log.UnknownChannel(_logger, code);
                    break;
            }
        }
        catch (JsonException ex)
        {
            Log.DeserializeFailed(_logger, ex);
        }
    }

    /// <summary>Handles welcome / ping / confirmation frames and <c>{"code":2000,"message":"..."}</c> status frames.</summary>
    private void ProcessControlFrame(JsonElement frame)
    {
        if (GetString(frame, "type") == "reject_subscription")
        {
            Log.ServerStatus(_logger, LogLevel.Warning, 0, "Subscription rejected: " + GetString(frame, "identifier"));
        }
        else if (frame.TryGetProperty("code", out var codeElement) && codeElement.TryGetInt32(out var status))
        {
            // 2000 = command succeeded, 3000 = connected; anything else is a failure.
            var level = status is 2000 or 3000 ? LogLevel.Debug : LogLevel.Warning;
            Log.ServerStatus(_logger, level, status, GetString(frame, "message"));
        }
    }

    private static string? GetString(JsonElement element, string name)
        => element.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.String ? value.GetString() : null;

    private async Task TransitionToAsync(StreamState next, Exception? error = null)
    {
        await _stateLock.WaitAsync().ConfigureAwait(false);
        StreamState previous;
        try
        {
            previous = State;
            State = next;
            if (error is not null)
            {
                LastException = error;
            }
        }
        finally
        {
            _stateLock.Release();
        }

        Log.StateTransition(_logger, previous, next);

        if (next == StreamState.Connected)
        {
            StartHeartbeatTimer();
        }
        else if (previous == StreamState.Connected)
        {
            StopHeartbeatTimer();
        }

        StateChanged?.Invoke(this, new StreamStateChangedEventArgs(previous, next, error));
    }

    private List<ChannelSubscription> ActiveSubscriptions(string channel)
    {
        lock (_activeSubs)
        {
            return _activeSubs.TryGetValue(channel, out var list) ? [.. list] : [];
        }
    }

    private void TrackSubscription(ChannelSubscription subscription)
    {
        lock (_activeSubs)
        {
            if (!_activeSubs.TryGetValue(subscription.Channel, out var list))
            {
                list = [];
                _activeSubs[subscription.Channel] = list;
            }

            list.Add(subscription);
        }
    }

    private void UntrackSubscription(ChannelSubscription subscription)
    {
        lock (_activeSubs)
        {
            if (_activeSubs.TryGetValue(subscription.Channel, out var list) && list.Remove(subscription) && list.Count == 0)
            {
                _activeSubs.Remove(subscription.Channel);
            }
        }
    }

    private void ValidateConnected()
    {
        if (State != StreamState.Connected)
        {
            throw new CoinGeckoStreamException(
                $"Cannot subscribe while stream is in state {State}. Call ConnectAsync first.");
        }
    }

    private void ValidateCapacity<T>(ChannelDispatcher<T> dispatcher)
    {
        if (dispatcher.Count >= _opts.MaxSubscriptionsPerChannel)
        {
            throw new CoinGeckoStreamException(
                $"Maximum subscriptions per channel ({_opts.MaxSubscriptionsPerChannel}) reached.");
        }
    }

    private void DisposeSocketSafe()
    {
        try
        {
            _ws?.Dispose();
        }
        catch (Exception ex)
        {
            Log.WsCloseException(_logger, ex);
        }

        _ws = null;
    }

    // ── JSON payload builders ────────────────────────────────────────────────

    /// <summary>Builds the inner <c>data</c> object. Values are either a string or a list of strings.</summary>
    private static string BuildPayload(string action, params (string Name, object Value)[] fields)
    {
        using var ms = new MemoryStream();
        using (var writer = new Utf8JsonWriter(ms))
        {
            writer.WriteStartObject();
            foreach (var (name, value) in fields)
            {
                if (value is string text)
                {
                    writer.WriteString(name, text);
                    continue;
                }

                writer.WriteStartArray(name);
                foreach (var item in (IEnumerable<string>)value)
                {
                    writer.WriteStringValue(item);
                }

                writer.WriteEndArray();
            }

            writer.WriteString("action", action);
            writer.WriteEndObject();
        }

        return Encoding.UTF8.GetString(ms.ToArray());
    }

    private static string BuildNewTokenFilter(IReadOnlyList<ChannelSubscription> subscriptions)
        => BuildPayload(
            "set_filter",
            ("network_ids", subscriptions.SelectMany(static s => s.Keys).Distinct().ToArray()),
            ("event_types", subscriptions.SelectMany(static s => s.EventTypes).Distinct().ToArray()));

    // ── Reconnect + heartbeat ──────────────────────────────────────

    private async Task StartReconnectAsync(Exception cause)
    {
        // The heartbeat and the receive loop can both notice the same dead socket.
        if (_disposed || Interlocked.Exchange(ref _reconnecting, 1) == 1)
        {
            return;
        }

        try
        {
            await TransitionToAsync(StreamState.Reconnecting, cause).ConfigureAwait(false);
            DisposeSocketSafe();

            for (var attempt = 1; attempt <= _opts.MaxReconnectAttempts; attempt++)
            {
                _reconnectAttempts = attempt;
                var delay = ComputeBackoff(attempt);
                try
                {
                    await Task.Delay(delay).ConfigureAwait(false);
                    if (_disposed)
                    {
                        return;
                    }

                    await OpenAndStartReceiveLoopAsync(CancellationToken.None).ConfigureAwait(false);
                    await RestoreSubscriptionsAsync(CancellationToken.None).ConfigureAwait(false);
                    await TransitionToAsync(StreamState.Connected, null).ConfigureAwait(false);
                    _reconnectAttempts = 0;
                    return;
                }
                catch (Exception ex)
                {
                    Log.ReconnectAttemptFailed(_logger, attempt, ex);
                }
            }

            await TransitionToAsync(StreamState.Faulted, cause).ConfigureAwait(false);
        }
        finally
        {
            Volatile.Write(ref _reconnecting, 0);
        }
    }

    private static TimeSpan ComputeBackoff(int attempt)
    {
        const int baseMs = 1000;
        const int cap = 30_000;
        var previousMs = Math.Min(cap, baseMs * (int)Math.Pow(2, Math.Min(10, attempt - 1)));
        var next = Random.Shared.Next(baseMs, Math.Max(baseMs + 1, previousMs * 3));
        return TimeSpan.FromMilliseconds(Math.Min(cap, next));
    }

    private async Task RestoreSubscriptionsAsync(CancellationToken ct)
    {
        await _sendLock.WaitAsync(ct).ConfigureAwait(false);
        try
        {
            string[] channels;
            lock (_activeSubs)
            {
                channels = [.. _activeSubs.Keys];
            }

            foreach (var channel in channels)
            {
                var subs = ActiveSubscriptions(channel);
                await FrameSender.SendSubscribeAsync(_ws!, channel, ct).ConfigureAwait(false);
                IEnumerable<string> payloads = channel == G4Channel ? [BuildNewTokenFilter(subs)] : subs.Select(static s => s.SetJson!);
                foreach (var payload in payloads)
                {
                    await FrameSender.SendMessageAsync(_ws!, channel, payload, ct).ConfigureAwait(false);
                }
            }
        }
        finally
        {
            _sendLock.Release();
        }
    }

    private void StartHeartbeatTimer()
    {
        _heartbeatTimer?.Dispose();
        _heartbeatTimer = new Timer(_ =>
        {
            if (State != StreamState.Connected)
            {
                return;
            }

            var elapsed = DateTimeOffset.UtcNow - _lastMessageAt;
            if (elapsed > _opts.HeartbeatTimeout)
            {
                _ = Task.Run(() => StartReconnectAsync(
                    new CoinGeckoStreamException($"Heartbeat timeout after {elapsed}.")));
            }
        }, state: null, dueTime: _opts.HeartbeatTimeout / 4, period: _opts.HeartbeatTimeout / 4);
    }

    private void StopHeartbeatTimer()
    {
        _heartbeatTimer?.Dispose();
        _heartbeatTimer = null;
    }

    // ── Log message definitions (CA1848) ─────────────────────────────────────

    private static partial class Log
    {
        [LoggerMessage(EventId = 1, Level = LogLevel.Debug, Message = "State transition: {Previous} → {Next}")]
        public static partial void StateTransition(ILogger logger, StreamState previous, StreamState next);

        [LoggerMessage(EventId = 2, Level = LogLevel.Debug, Message = "Unknown channel: {Channel}")]
        public static partial void UnknownChannel(ILogger logger, string channel);

        [LoggerMessage(EventId = 3, Level = LogLevel.Debug, Message = "Failed to parse a server frame.")]
        public static partial void DeserializeFailed(ILogger logger, Exception ex);

        [LoggerMessage(EventId = 4, Level = LogLevel.Debug, Message = "Exception during WebSocket close.")]
        public static partial void WsCloseException(ILogger logger, Exception ex);

        [LoggerMessage(EventId = 5, Level = LogLevel.Debug, Message = "Reconnect attempt {Attempt} failed")]
        public static partial void ReconnectAttemptFailed(ILogger logger, int attempt, Exception ex);

        [LoggerMessage(EventId = 6, Message = "Server status {Code}: {ServerMessage}")]
        public static partial void ServerStatus(ILogger logger, LogLevel level, int code, string? serverMessage);
    }
}
