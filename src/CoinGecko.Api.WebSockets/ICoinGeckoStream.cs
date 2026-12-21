using CoinGecko.Api.WebSockets.Ticks;

namespace CoinGecko.Api.WebSockets;

/// <summary>Streaming client for CoinGecko's WebSocket API (beta).</summary>
public interface ICoinGeckoStream : IAsyncDisposable
{
    /// <summary>Current state.</summary>
    StreamState State { get; }

    /// <summary>Last exception that caused a transition away from <see cref="StreamState.Connected"/>, or null if healthy.</summary>
    Exception? LastException { get; }

    /// <summary>Raised on every state transition.</summary>
    event EventHandler<StreamStateChangedEventArgs>? StateChanged;

    /// <summary>Open the WebSocket and enter <see cref="StreamState.Connected"/>.</summary>
    Task ConnectAsync(CancellationToken ct = default);

    /// <summary>Gracefully close. Enters <see cref="StreamState.Disconnected"/>.</summary>
    Task DisconnectAsync(CancellationToken ct = default);

    /// <summary>C1: subscribe to coin prices. Disposing the returned handle unsubscribes just this subscription.</summary>
    Task<IAsyncDisposable> SubscribeCoinPricesAsync(
        IReadOnlyList<string> coinIds,
        IReadOnlyList<string> vsCurrencies,
        Action<CoinPriceTick> onTick,
        CancellationToken ct = default);

    /// <summary>G1: subscribe to onchain token prices. Tokens are <c>network_id:address</c> pairs.</summary>
    Task<IAsyncDisposable> SubscribeOnchainTokenPricesAsync(
        IReadOnlyList<string> networkAndTokenAddresses,
        Action<OnchainTokenPriceTick> onTick,
        CancellationToken ct = default);

    /// <summary>G2: subscribe to DEX pool trades. Pools are <c>network_id:pool_address</c> pairs.</summary>
    Task<IAsyncDisposable> SubscribeDexTradesAsync(
        IReadOnlyList<string> networkAndPoolAddresses,
        Action<DexTrade> onTrade,
        CancellationToken ct = default);

    /// <summary>G3: subscribe to DEX OHLCV candles.</summary>
    /// <param name="networkAndPoolAddresses"><c>network_id:pool_address</c> pairs.</param>
    /// <param name="interval"><c>1s</c>, <c>1m</c>, <c>5m</c>, <c>15m</c>, <c>1h</c>, <c>2h</c>, <c>4h</c>, <c>8h</c>, <c>12h</c> or <c>1d</c>.</param>
    /// <param name="token"><c>base</c> or <c>quote</c>.</param>
    /// <param name="onCandle">Called for every candle update.</param>
    /// <param name="ct">Cancellation token.</param>
    Task<IAsyncDisposable> SubscribeDexOhlcvAsync(
        IReadOnlyList<string> networkAndPoolAddresses,
        string interval,
        string token,
        Action<OnchainOhlcvCandle> onCandle,
        CancellationToken ct = default);

    /// <summary>G4: subscribe to new tokens and launchpad graduations on the given networks (Analyst+).</summary>
    /// <param name="networkIds">Network ids to stream.</param>
    /// <param name="onToken">Called for every matching event.</param>
    /// <param name="eventTypes">Values from <see cref="OnchainNewTokenEventTypes"/>; <c>null</c> or empty for all.</param>
    /// <param name="ct">Cancellation token.</param>
    Task<IAsyncDisposable> SubscribeNewTokensAsync(
        IReadOnlyList<string> networkIds,
        Action<OnchainNewToken> onToken,
        IReadOnlyList<string>? eventTypes = null,
        CancellationToken ct = default);

    /// <summary>G5: subscribe to rolling buy/sell statistics of DEX pools. Pools are <c>network_id:pool_address</c> pairs.</summary>
    Task<IAsyncDisposable> SubscribePoolStatsAsync(
        IReadOnlyList<string> networkAndPoolAddresses,
        Action<OnchainPoolStats> onStats,
        CancellationToken ct = default);
}
