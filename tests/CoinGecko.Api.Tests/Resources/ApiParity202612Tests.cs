using System.Net;
using System.Text;
using CoinGecko.Api.Internal;
using CoinGecko.Api.Models;
using CoinGecko.Api.Models.News;
using CoinGecko.Api.Models.Onchain;
using CoinGecko.Api.Resources;
using CoinGecko.Api.Tests.Infra;

namespace CoinGecko.Api.Tests.Resources;

/// <summary>Endpoints added or reshaped to match the December 2026 API reference.</summary>
public class ApiParity202612Tests
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private static (HttpClient Http, StubHandler Stub) Reply(params string[] bodies)
    {
        var next = 0;
        var stub = new StubHandler((_, _) => new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent(bodies[Math.Min(next++, bodies.Length - 1)], Encoding.UTF8, "application/json"),
        });
        return (new HttpClient(stub) { BaseAddress = new Uri("https://pro-api.coingecko.com/api/v3/") }, stub);
    }

    private static string Sent(StubHandler stub, int index = 0)
        => Uri.UnescapeDataString(stub.Received[index].RequestUri!.PathAndQuery)["/api/v3".Length..];

    [Fact]
    public async Task Rwas_markets()
    {
        var (http, stub) = Reply("""[{"id":"nvidia","symbol":"nvda","name":"NVIDIA","asset_type":"stock","tokenized_market_data":{"current_price":180.5,"market_cap":1000}}]""");
        var rows = await new RwasClient(http).GetMarketsAsync(new RwaMarketsOptions { AssetType = "stock", PerPage = 5 }, Ct);

        Sent(stub).ShouldStartWith("/rwas/markets?");
        Sent(stub).ShouldContain("asset_type=stock");
        Sent(stub).ShouldContain("per_page=5");
        rows.ShouldHaveSingleItem().TokenizedMarketData!.CurrentPrice.ShouldBe(180.5m);
    }

    [Fact]
    public async Task Rwas_tickers_require_basic()
    {
        var (http, stub) = Reply("""{"name":"NVIDIA","tickers":[]}""");
        await new RwasClient(http).GetTickersAsync("nvidia", ct: Ct);

        Sent(stub).ShouldStartWith("/rwas/nvidia/tickers");
        stub.Received[0].GetRequiredPlan().ShouldBe(CoinGeckoPlan.Basic);
    }

    [Theory]
    [InlineData(TreasuryEntityType.Company, "companies")]
    [InlineData(TreasuryEntityType.Government, "governments")]
    public async Task Treasury_holdings_expose_either_list_as_entities(TreasuryEntityType type, string segment)
    {
        var (http, stub) = Reply($$"""{"total_holdings":10.5,"{{segment}}":[{"name":"Holder","country":"US","total_holdings":10.5}]}""");
        var holdings = await new TreasuryClient(http).GetHoldingsByCoinAsync(type, "bitcoin", ct: Ct);

        Sent(stub).ShouldStartWith($"/{segment}/public_treasury/bitcoin");
        holdings.Entities.ShouldHaveSingleItem().TotalHoldings.ShouldBe(10.5m);
        stub.Received[0].GetRequiredPlan().ShouldBeNull();
    }

    [Fact]
    public async Task Fear_and_greed_chart()
    {
        var (http, stub) = Reply("""{"fear_and_greed":[[1792281600000,44,"fear"],[1792368000000,80,"extreme_greed"]]}""");
        var points = await new GlobalClient(http).GetFearAndGreedChartAsync(MarketChartRange.SevenDays, Ct);

        Sent(stub).ShouldBe("/global/fear_and_greed_chart?days=7");
        points.ShouldBe(
        [
            new FearAndGreedPoint(DateTimeOffset.FromUnixTimeMilliseconds(1792281600000), 44, "fear"),
            new FearAndGreedPoint(DateTimeOffset.FromUnixTimeMilliseconds(1792368000000), 80, "extreme_greed"),
        ]);
    }

    [Fact]
    public async Task Exchange_volume_range_accepts_fractional_timestamps()
    {
        var (http, _) = Reply("""[[1767282600000.0,"100719.0303"]]""");
        var points = await new ExchangesClient(http).GetVolumeChartRangeAsync("binance", DateTimeOffset.UnixEpoch, DateTimeOffset.UnixEpoch.AddDays(1), Ct);

        points.ShouldHaveSingleItem().Timestamp.ShouldBe(DateTimeOffset.FromUnixTimeMilliseconds(1767282600000));
    }

    [Fact]
    public async Task Insights()
    {
        var (http, stub) = Reply("""[{"title":"Up","description":"Because","related_coin_ids":["bitcoin"]}]""");
        var rows = await new NewsClient(http).GetInsightsAsync(new InsightsOptions { CoinId = "bitcoin" }, Ct);

        Sent(stub).ShouldStartWith("/insights?");
        Sent(stub).ShouldContain("coin_id=bitcoin");
        rows.ShouldHaveSingleItem().RelatedCoinIds.ShouldBe(["bitcoin"]);
        stub.Received[0].GetRequiredPlan().ShouldBe(CoinGeckoPlan.Analyst);
    }

    [Fact]
    public async Task Derivative_tickers_send_paging()
    {
        var (http, stub) = Reply("[]");
        await new DerivativesClient(http).GetTickersAsync(new DerivativeTickersOptions { PerPage = 10, Page = 2 }, Ct);

        Sent(stub).ShouldContain("per_page=10");
        Sent(stub).ShouldContain("page=2");
    }

    [Fact]
    public async Task Wallet_balances()
    {
        var (http, stub) = Reply("""{"data":{"id":"0xw","type":"wallet","attributes":{"total_value_usd":"12.5","balances":[{"network":"eth","symbol":"ETH","balance":"0.5","value_usd":"12.5"}]}}}""");
        var wallet = await new OnchainClient(http).GetWalletBalancesAsync("0xw", ["eth", "base"], ct: Ct);

        Sent(stub).ShouldStartWith("/onchain/wallets/0xw/balances?");
        Sent(stub).ShouldContain("networks=eth,base");
        wallet.Attributes!.TotalValueUsd.ShouldBe(12.5m);
        wallet.Attributes.Balances!.ShouldHaveSingleItem().Balance.ShouldBe(0.5m);
    }

    [Fact]
    public async Task Included_resources_are_attached_to_their_references()
    {
        var (http, _) = Reply("""{"data":{"id":"eth_0xp","type":"pool","attributes":{"name":"A / B"},"relationships":{"base_token":{"data":{"id":"eth_0xa","type":"token"}},"quote_token":{"data":{"id":"eth_0xb","type":"token"}}}},"included":[{"id":"eth_0xa","type":"token","attributes":{"symbol":"AAA"}}]}""");
        var pool = await new OnchainClient(http).GetPoolAsync("eth", "0xp", ct: Ct);

        pool.Relationships!.BaseToken!.Data!.Attributes!["symbol"]!.GetValue<string>().ShouldBe("AAA");
        pool.Relationships.QuoteToken!.Data!.Attributes.ShouldBeNull();
    }

    [Fact]
    public async Task Cursor_enumeration_follows_next_cursor_until_it_ends()
    {
        static string Page(string id, string cursor) => $$$"""{"data":[{"id":"{{{id}}}","type":"trade","attributes":{} }],"meta":{"next_cursor":{{{cursor}}}}}""";
        var (http, stub) = Reply(Page("1", "\"c1\""), Page("2", "\"c2\""), Page("3", "null"));

        var ids = new List<string?>();
        await foreach (var trade in new OnchainClient(http).EnumerateTokenTradesAsync("eth", "0xt", ct: Ct))
        {
            ids.Add(trade.Id);
        }

        ids.ShouldBe(["1", "2", "3"]);
        stub.Received.Count.ShouldBe(3);
        Sent(stub, 1).ShouldContain("cursor=c1");
        Sent(stub, 2).ShouldContain("cursor=c2");
    }

    [Fact]
    public async Task Cursor_enumeration_stops_on_a_repeated_cursor()
    {
        var (http, stub) = Reply("""{"data":[{"id":"1","type":"trade"}],"meta":{"next_cursor":"same"}}""");
        var count = 0;
        await foreach (var _ in new OnchainClient(http).EnumerateTokenTradesAsync("eth", "0xt", ct: Ct))
        {
            count++;
        }

        count.ShouldBe(2);
        stub.Received.Count.ShouldBe(2);
    }

    [Fact]
    public async Task Pool_trades_only_require_analyst_for_the_paid_parameters()
    {
        var (http, stub) = Reply("""{"data":[]}""");
        var sut = new OnchainClient(http);
        await sut.GetPoolTradesAsync("eth", "0xp", ct: Ct);
        await sut.GetPoolTradesAsync("eth", "0xp", new OnchainTradesOptions { Cursor = "c" }, Ct);

        stub.Received[0].GetRequiredPlan().ShouldBeNull();
        stub.Received[1].GetRequiredPlan().ShouldBe(CoinGeckoPlan.Analyst);
    }
}
