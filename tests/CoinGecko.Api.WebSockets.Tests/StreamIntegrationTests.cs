using System.Text.Json;
using CoinGecko.Api.WebSockets;
using CoinGecko.Api.WebSockets.Tests.Infra;
using CoinGecko.Api.WebSockets.Ticks;
using Microsoft.Extensions.Logging.Abstractions;

namespace CoinGecko.Api.WebSockets.Tests;

public sealed class StreamIntegrationTests
{
    private static CoinGeckoStream Build(Uri serverUri, Action<CoinGeckoStreamOptions>? tweak = null)
    {
        var opts = new CoinGeckoStreamOptions
        {
            BaseAddress = serverUri,
            ApiKey = "test-key",
            AutoReconnect = false,
            HeartbeatTimeout = TimeSpan.FromSeconds(30), // default; override per test
            MaxReconnectAttempts = 3,
        };
        tweak?.Invoke(opts);
        return new CoinGeckoStream(opts, NullLogger<CoinGeckoStream>.Instance);
    }

    [Fact]
    public async Task ConnectAsync_transitions_through_Connecting_to_Connected()
    {
        await using var server = await FakeCoinGeckoStreamServer.StartAsync();
        await using var stream = Build(server.Uri);

        var states = new List<StreamState>();
        stream.StateChanged += (_, e) => states.Add(e.Current);

        await stream.ConnectAsync(TestContext.Current.CancellationToken);

        stream.State.ShouldBe(StreamState.Connected);
        states.ShouldContain(StreamState.Connecting);
        states.ShouldContain(StreamState.Connected);
    }

    [Fact]
    public async Task DisconnectAsync_transitions_to_Disconnected()
    {
        await using var server = await FakeCoinGeckoStreamServer.StartAsync();
        await using var stream = Build(server.Uri);

        await stream.ConnectAsync(TestContext.Current.CancellationToken);
        await stream.DisconnectAsync(TestContext.Current.CancellationToken);

        stream.State.ShouldBe(StreamState.Disconnected);
    }

    [Fact]
    public async Task SubscribeCoinPricesAsync_receives_canned_C1_push()
    {
        await using var server = await FakeCoinGeckoStreamServer.StartAsync();
        await using var stream = Build(server.Uri);
        await stream.ConnectAsync(TestContext.Current.CancellationToken);

        CoinPriceTick? received = null;
        var signal = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);

        var sub = await stream.SubscribeCoinPricesAsync(
            coinIds: ["ethereum"],
            vsCurrencies: ["usd"],
            onTick: tick => { received = tick; signal.TrySetResult(true); },
            TestContext.Current.CancellationToken);

        // Give the client a moment to send the subscribe + set_tokens frames before we push.
        await Task.Delay(100, TestContext.Current.CancellationToken);

        await server.PushAsync("""
            {"c":"C1","i":"ethereum","vs":"usd","p":2591.08,"pp":1.38,"m":312938652962.8,"v":20460612214.8,"t":1747808150.269}
            """, TestContext.Current.CancellationToken);

        await signal.Task.WaitAsync(TimeSpan.FromSeconds(5), TestContext.Current.CancellationToken);

        received.ShouldNotBeNull();
        received!.CoinId.ShouldBe("ethereum");
        received.Price.ShouldBe(2591.08m);

        await sub.DisposeAsync();
    }

    [Fact]
    public async Task SubscribeDexTradesAsync_receives_canned_G2_push()
    {
        await using var server = await FakeCoinGeckoStreamServer.StartAsync();
        await using var stream = Build(server.Uri);
        await stream.ConnectAsync(TestContext.Current.CancellationToken);

        DexTrade? received = null;
        var signal = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);

        var sub = await stream.SubscribeDexTradesAsync(
            networkAndPoolAddresses: ["bsc:0x172fcd41e0913e95784454622d1c3724f546f849"],
            onTrade: t => { received = t; signal.TrySetResult(true); },
            TestContext.Current.CancellationToken);

        await Task.Delay(100, TestContext.Current.CancellationToken);

        await server.PushAsync("""
            {"c":"G2","n":"bsc","pa":"0x172fcd41e0913e95784454622d1c3724f546f849","tx":"0xabc","ty":"b","to":1.5,"toq":3000,"vo":2500,"pc":0.01,"pu":1.67,"t":1747808150000}
            """, TestContext.Current.CancellationToken);

        await signal.Task.WaitAsync(TimeSpan.FromSeconds(5), TestContext.Current.CancellationToken);

        received.ShouldNotBeNull();
        received!.NetworkId.ShouldBe("bsc");
        received.TxHash.ShouldBe("0xabc");
        received.Timestamp.ToUnixTimeMilliseconds().ShouldBe(1747808150000L);

        await sub.DisposeAsync();
    }

    [Fact]
    public async Task SubscribeDexOhlcvAsync_receives_canned_G3_push()
    {
        await using var server = await FakeCoinGeckoStreamServer.StartAsync();
        await using var stream = Build(server.Uri);
        await stream.ConnectAsync(TestContext.Current.CancellationToken);

        OnchainOhlcvCandle? received = null;
        var signal = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);

        var sub = await stream.SubscribeDexOhlcvAsync(
            networkAndPoolAddresses: ["bsc:0x172fcd41"],
            interval: "1m",
            token: "base",
            onCandle: c => { received = c; signal.TrySetResult(true); },
            TestContext.Current.CancellationToken);

        await Task.Delay(100, TestContext.Current.CancellationToken);

        await server.PushAsync("""
            {"ch":"G3","n":"bsc","pa":"0x172fcd41","to":"base","i":"1m","o":1.0,"h":2.0,"l":0.5,"c":1.5,"v":1000,"t":1747808100}
            """, TestContext.Current.CancellationToken);

        await signal.Task.WaitAsync(TimeSpan.FromSeconds(5), TestContext.Current.CancellationToken);

        received.ShouldNotBeNull();
        received!.Interval.ShouldBe("1m");
        received.Open.ShouldBe(1.0m);
        received.Close.ShouldBe(1.5m);

        await sub.DisposeAsync();
    }

    [Fact]
    public async Task Subscription_dispose_records_unset_frame_on_server()
    {
        await using var server = await FakeCoinGeckoStreamServer.StartAsync();
        await using var stream = Build(server.Uri);
        await stream.ConnectAsync(TestContext.Current.CancellationToken);

        var sub = await stream.SubscribeCoinPricesAsync(
            ["bitcoin"], ["usd"], _ => { },
            TestContext.Current.CancellationToken);

        // Wait for subscribe + set_tokens frames to arrive at server.
        await Task.Delay(150, TestContext.Current.CancellationToken);
        await sub.DisposeAsync();
        await Task.Delay(150, TestContext.Current.CancellationToken);

        var frames = server.ReceivedFrames;
        // The data field is a JSON-encoded string, so the action key appears as \":\"unset_tokens\"
        // in the raw wire frame recorded by the server.
        frames.ShouldContain(f => f.Contains("unset_tokens", StringComparison.Ordinal));
    }

    [Fact]
    public async Task Subscription_cap_throws_on_101st_subscription()
    {
        await using var server = await FakeCoinGeckoStreamServer.StartAsync();
        await using var stream = Build(server.Uri, o => o.MaxSubscriptionsPerChannel = 2);
        await stream.ConnectAsync(TestContext.Current.CancellationToken);

        await stream.SubscribeCoinPricesAsync(["a"], ["usd"], _ => { }, TestContext.Current.CancellationToken);
        await stream.SubscribeCoinPricesAsync(["b"], ["usd"], _ => { }, TestContext.Current.CancellationToken);

        await Should.ThrowAsync<CoinGeckoStreamException>(
            () => stream.SubscribeCoinPricesAsync(["c"], ["usd"], _ => { }, TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task Heartbeat_timeout_triggers_reconnect_when_AutoReconnect_is_true()
    {
        await using var server = await FakeCoinGeckoStreamServer.StartAsync();
        await using var stream = Build(server.Uri, o =>
        {
            o.AutoReconnect = true;
            o.MaxReconnectAttempts = 2;
            o.HeartbeatTimeout = TimeSpan.FromMilliseconds(500);
        });

        var transitioned = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
        stream.StateChanged += (_, e) =>
        {
            if (e.Current == StreamState.Reconnecting) { transitioned.TrySetResult(true); }
        };

        await stream.ConnectAsync(TestContext.Current.CancellationToken);

        // Wait past heartbeat timeout with no server activity.
        await transitioned.Task.WaitAsync(TimeSpan.FromSeconds(5), TestContext.Current.CancellationToken);

        stream.State.ShouldBeOneOf(StreamState.Reconnecting, StreamState.Connected, StreamState.Faulted);
    }

    [Fact]
    public async Task MaxReconnectAttempts_exhausted_transitions_to_Faulted()
    {
        var server = await FakeCoinGeckoStreamServer.StartAsync();
        var faulted = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);

        await using var stream = Build(server.Uri, o =>
        {
            o.AutoReconnect = true;
            o.MaxReconnectAttempts = 1;
            o.HeartbeatTimeout = TimeSpan.FromMilliseconds(300);
        });

        stream.StateChanged += (_, e) =>
        {
            if (e.Current == StreamState.Faulted) { faulted.TrySetResult(true); }
        };

        try
        {
            await stream.ConnectAsync(TestContext.Current.CancellationToken);

            // Kill the server so reconnect will fail.
            await server.DisposeAsync();

            await faulted.Task.WaitAsync(TimeSpan.FromSeconds(10), TestContext.Current.CancellationToken);
            stream.State.ShouldBe(StreamState.Faulted);
            stream.LastException.ShouldNotBeNull();
        }
        finally
        {
            // server already disposed above; just dispose stream (handled by await using)
        }
    }

    [Fact]
    public async Task Wrapped_ActionCable_pushes_are_still_dispatched()
    {
        await using var server = await FakeCoinGeckoStreamServer.StartAsync();
        await using var stream = Build(server.Uri);
        await stream.ConnectAsync(TestContext.Current.CancellationToken);
        var received = NewSignal<CoinPriceTick>();
        await stream.SubscribeCoinPricesAsync(["ethereum"], ["usd"], t => received.TrySetResult(t), TestContext.Current.CancellationToken);

        await server.PushAsync("""
            {"identifier":"{\"channel\":\"CGSimplePrice\"}","message":{"c":"C1","i":"ethereum","vs":"usd","p":null,"t":1747808150}}
            """, TestContext.Current.CancellationToken);

        var tick = await received.Task.WaitAsync(Timeout, TestContext.Current.CancellationToken);
        tick.CoinId.ShouldBe("ethereum");
        tick.Price.ShouldBeNull();
    }

    [Fact]
    public async Task Status_and_malformed_frames_do_not_stop_the_stream()
    {
        await using var server = await FakeCoinGeckoStreamServer.StartAsync();
        await using var stream = Build(server.Uri);
        await stream.ConnectAsync(TestContext.Current.CancellationToken);
        var received = NewSignal<OnchainPoolStats>();
        await stream.SubscribePoolStatsAsync(["eth:0xpool"], t => received.TrySetResult(t), TestContext.Current.CancellationToken);

        foreach (var frame in new[]
        {
            """{"code":3000,"message":"Connection established","uuid":"x"}""",
            """{"type":"confirm_subscription","identifier":"{\"channel\":\"OnchainPoolStats\"}"}""",
            """{"code":4001,"message":"nope"}""",
            """{"type":"ping","message":1747808150}""",
            "not json",
            "[]",
            """{"c":"Z9"}""",
            """{"c":"G5","n":"eth","pa":"0xpool","m5":{"b":42,"s":36,"by":40,"sl":31,"bvo":15193.07,"svo":43904.49},"h24":{"b":null},"t":1790552626}""",
        })
        {
            await server.PushAsync(frame, TestContext.Current.CancellationToken);
        }

        var stats = await received.Task.WaitAsync(Timeout, TestContext.Current.CancellationToken);
        stats.M5!.Buys.ShouldBe(42);
        stats.M5.SellVolumeUsd.ShouldBe(43904.49m);
        stats.H24!.Buys.ShouldBeNull();
        stats.Timestamp.ToUnixTimeSeconds().ShouldBe(1790552626L);
        stream.State.ShouldBe(StreamState.Connected);
    }

    [Fact]
    public async Task Subscribe_and_unsubscribe_send_the_documented_payloads()
    {
        await using var server = await FakeCoinGeckoStreamServer.StartAsync();
        await using var stream = Build(server.Uri);
        await stream.ConnectAsync(TestContext.Current.CancellationToken);
        var ct = TestContext.Current.CancellationToken;

        var handles = new[]
        {
            await stream.SubscribeCoinPricesAsync(["bitcoin"], ["usd", "eur"], _ => { }, ct),
            await stream.SubscribeOnchainTokenPricesAsync(["bsc:0xt"], _ => { }, ct),
            await stream.SubscribeDexTradesAsync(["bsc:0xp"], _ => { }, ct),
            await stream.SubscribeDexOhlcvAsync(["bsc:0xp"], "1m", "base", _ => { }, ct),
            await stream.SubscribeNewTokensAsync(["solana"], _ => { }, ["dex_new"], ct),
            await stream.SubscribePoolStatsAsync(["eth:0xp"], _ => { }, ct),
        };
        foreach (var handle in handles)
        {
            await handle.DisposeAsync();
        }

        (await server.WaitForFramesAsync(23)).Select(Describe).ShouldBe(
        [
            "subscribe CGSimplePrice",
            """message CGSimplePrice {"coin_id":["bitcoin"],"vs_currencies":["usd","eur"],"action":"set_tokens"}""",
            "subscribe OnchainSimpleTokenPrice",
            """message OnchainSimpleTokenPrice {"network_id:token_addresses":["bsc:0xt"],"action":"set_tokens"}""",
            "subscribe OnchainTrade",
            """message OnchainTrade {"network_id:pool_addresses":["bsc:0xp"],"action":"set_pools"}""",
            "subscribe OnchainOHLCV",
            """message OnchainOHLCV {"network_id:pool_addresses":["bsc:0xp"],"interval":"1m","token":"base","action":"set_pools"}""",
            "subscribe OnchainNewToken",
            """message OnchainNewToken {"network_ids":["solana"],"event_types":["dex_new"],"action":"set_filter"}""",
            "subscribe OnchainPoolStats",
            """message OnchainPoolStats {"network_id:pool_addresses":["eth:0xp"],"action":"set_pools"}""",
            """message CGSimplePrice {"coin_id":["bitcoin"],"action":"unset_tokens"}""",
            "unsubscribe CGSimplePrice",
            """message OnchainSimpleTokenPrice {"network_id:token_addresses":["bsc:0xt"],"action":"unset_tokens"}""",
            "unsubscribe OnchainSimpleTokenPrice",
            """message OnchainTrade {"network_id:pool_addresses":["bsc:0xp"],"action":"unset_pools"}""",
            "unsubscribe OnchainTrade",
            """message OnchainOHLCV {"network_id:pool_addresses":["bsc:0xp"],"interval":"1m","token":"base","action":"unset_pools"}""",
            "unsubscribe OnchainOHLCV",
            "unsubscribe OnchainNewToken",
            """message OnchainPoolStats {"network_id:pool_addresses":["eth:0xp"],"action":"unset_pools"}""",
            "unsubscribe OnchainPoolStats",
        ]);
    }

    [Fact]
    public async Task Disposing_one_subscription_keeps_keys_another_one_still_needs()
    {
        await using var server = await FakeCoinGeckoStreamServer.StartAsync();
        await using var stream = Build(server.Uri);
        await stream.ConnectAsync(TestContext.Current.CancellationToken);
        var ct = TestContext.Current.CancellationToken;

        var first = await stream.SubscribeDexTradesAsync(["eth:a", "eth:b"], _ => { }, ct);
        await stream.SubscribeDexTradesAsync(["eth:b"], _ => { }, ct);
        await first.DisposeAsync();

        var frames = await server.WaitForFramesAsync(4);
        frames.Count.ShouldBe(4);
        Describe(frames[3]).ShouldBe("""message OnchainTrade {"network_id:pool_addresses":["eth:a"],"action":"unset_pools"}""");
    }

    [Fact]
    public async Task New_token_subscribers_share_one_filter_but_only_see_their_own_events()
    {
        await using var server = await FakeCoinGeckoStreamServer.StartAsync();
        await using var stream = Build(server.Uri);
        await stream.ConnectAsync(TestContext.Current.CancellationToken);
        var ct = TestContext.Current.CancellationToken;
        var solana = new List<OnchainNewToken>();
        var received = NewSignal<OnchainNewToken>();

        await stream.SubscribeNewTokensAsync(["solana"], solana.Add, [OnchainNewTokenEventTypes.LaunchpadNew], ct);
        var baseSub = await stream.SubscribeNewTokensAsync(["base"], t => received.TrySetResult(t), ct: ct);

        var frames = await server.WaitForFramesAsync(3);
        Describe(frames[2]).ShouldBe(
            """message OnchainNewToken {"network_ids":["solana","base"],"event_types":["launchpad_new","launchpad_graduated","dex_new"],"action":"set_filter"}""");

        await server.PushAsync("""{"c":"G4","ty":"dex_new","n":"solana","ta":"ignored","t":1796616643}""", ct);
        await server.PushAsync("""{"c":"G4","ty":"launchpad_new","n":"solana","ta":"mine","tn":null,"tsy":null,"pa":"p","fpa":null,"t":1796616643}""", ct);
        await server.PushAsync("""{"c":"G4","ty":"dex_new","n":"base","ta":"theirs","t":1796616643}""", ct);

        (await received.Task.WaitAsync(Timeout, ct)).TokenAddress.ShouldBe("theirs");
        solana.ShouldHaveSingleItem().TokenAddress.ShouldBe("mine");

        await baseSub.DisposeAsync();
        frames = await server.WaitForFramesAsync(4);
        Describe(frames[3]).ShouldBe("""message OnchainNewToken {"network_ids":["solana"],"event_types":["launchpad_new"],"action":"set_filter"}""");
    }

    [Fact]
    public async Task Server_close_reconnects_and_restores_subscriptions()
    {
        await using var server = await FakeCoinGeckoStreamServer.StartAsync();
        await using var stream = Build(server.Uri, o => o.AutoReconnect = true);
        await stream.ConnectAsync(TestContext.Current.CancellationToken);
        var ct = TestContext.Current.CancellationToken;
        await stream.SubscribeNewTokensAsync(["solana"], _ => { }, ["dex_new"], ct);
        await stream.SubscribeNewTokensAsync(["base"], _ => { }, ["dex_new"], ct);
        await server.WaitForFramesAsync(3);
        var reconnected = NewSignal<bool>();
        stream.StateChanged += (_, e) =>
        {
            if (e.Previous == StreamState.Reconnecting && e.Current == StreamState.Connected) { reconnected.TrySetResult(true); }
        };

        await server.CloseCurrentSocketAsync();

        await reconnected.Task.WaitAsync(TimeSpan.FromSeconds(15), ct);
        var frames = await server.WaitForFramesAsync(5);
        Describe(frames[3]).ShouldBe("subscribe OnchainNewToken");
        Describe(frames[4]).ShouldBe("""message OnchainNewToken {"network_ids":["solana","base"],"event_types":["dex_new"],"action":"set_filter"}""");
    }

    [Fact]
    public async Task Server_close_faults_the_stream_when_AutoReconnect_is_false()
    {
        await using var server = await FakeCoinGeckoStreamServer.StartAsync();
        await using var stream = Build(server.Uri);
        var faulted = NewSignal<bool>();
        stream.StateChanged += (_, e) =>
        {
            if (e.Current == StreamState.Faulted) { faulted.TrySetResult(true); }
        };
        await stream.ConnectAsync(TestContext.Current.CancellationToken);
        await server.WaitForConnectionAsync();

        await server.CloseCurrentSocketAsync();

        await faulted.Task.WaitAsync(Timeout, TestContext.Current.CancellationToken);
        stream.LastException.ShouldBeOfType<CoinGeckoStreamException>();
    }

    private static readonly TimeSpan Timeout = TimeSpan.FromSeconds(5);

    private static TaskCompletionSource<T> NewSignal<T>() => new(TaskCreationOptions.RunContinuationsAsynchronously);

    /// <summary>Flattens a client frame to <c>command channel data</c>.</summary>
    private static string Describe(string frame)
    {
        using var doc = JsonDocument.Parse(frame);
        using var identifier = JsonDocument.Parse(doc.RootElement.GetProperty("identifier").GetString()!);
        var text = $"{doc.RootElement.GetProperty("command").GetString()} {identifier.RootElement.GetProperty("channel").GetString()}";
        return doc.RootElement.TryGetProperty("data", out var data) ? $"{text} {data.GetString()}" : text;
    }
}
