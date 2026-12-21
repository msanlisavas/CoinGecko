using System.Text.Json;
using CoinGecko.Api;
using CoinGecko.Api.Models;
using CoinGecko.Api.Models.News;
using CoinGecko.Api.Models.Onchain;
using CoinGecko.Api.Resources;
using Microsoft.Extensions.AI;
using NSubstitute;

namespace CoinGecko.Api.AiAgentHub.Tests;

public class MarketDataToolTests
{
    private readonly ICoinGeckoClient _gecko = Substitute.For<ICoinGeckoClient>();

    private async Task<string> InvokeAsync(string name, Dictionary<string, object?>? args = null)
    {
        var tool = CoinGeckoAiTools.Create(_gecko).Single(t => t.Name == name);
        return JsonSerializer.Serialize(await tool.InvokeAsync(new AIFunctionArguments(args ?? []), TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task get_coin_insights()
    {
        _gecko.News.GetInsightsAsync(Arg.Is<InsightsOptions?>(o => o!.CoinId == "bitcoin" && o.PerPage == 20), Arg.Any<CancellationToken>())
            .Returns([new Insight { Title = "Why BTC is up" }]);
        (await InvokeAsync("get_coin_insights", new() { ["coinId"] = "bitcoin", ["maxItems"] = 99 })).ShouldContain("Why BTC is up");
    }

    [Fact]
    public async Task get_market_sentiment()
    {
        _gecko.Global.GetAsync(Arg.Any<CancellationToken>())
            .Returns(new GlobalMarket { FearAndGreedIndex = new FearAndGreedIndex { Value = 44, Sentiment = "fear" } });
        var json = await InvokeAsync("get_market_sentiment");
        json.ShouldContain("44");
        json.ShouldContain("fear");
    }

    [Fact]
    public async Task get_rwa_markets()
    {
        _gecko.Rwas.GetMarketsAsync(Arg.Is<RwaMarketsOptions?>(o => o!.AssetType == "stock"), Arg.Any<CancellationToken>())
            .Returns([new RwaMarket { Id = "nvidia" }]);
        (await InvokeAsync("get_rwa_markets", new() { ["assetType"] = "stock", ["limit"] = 5 })).ShouldContain("nvidia");
    }

    [Fact]
    public async Task get_treasury_holders()
    {
        var holdings = JsonSerializer.Deserialize<PublicTreasuryHoldings>("""{"governments":[{"name":"Bhutan","total_holdings":10}]}""")!;
        _gecko.Treasury.GetHoldingsByCoinAsync(TreasuryEntityType.Government, "bitcoin", Arg.Any<PublicTreasuryOptions?>(), Arg.Any<CancellationToken>())
            .Returns(holdings);
        (await InvokeAsync("get_treasury_holders", new() { ["coinId"] = "bitcoin", ["governments"] = true, ["limit"] = 5 })).ShouldContain("Bhutan");
    }

    [Fact]
    public async Task get_derivatives_overview()
    {
        _gecko.Derivatives.GetUnderlyingsAsync(Arg.Any<DerivativeUnderlyingsOptions?>(), Arg.Any<CancellationToken>())
            .Returns([new DerivativeUnderlying { Id = "bitcoin", OpenInterest = 777m }]);
        (await InvokeAsync("get_derivatives_overview", new() { ["coinIds"] = null, ["limit"] = 5 })).ShouldContain("777");
    }

    [Fact]
    public async Task screen_coins()
    {
        _gecko.Coins.GetMegafilterAsync("usd", Arg.Is<CoinMegafilterOptions?>(o => o!.MarketCapUsdMin == 1000m && o.PriceChangePercentageDuration == "24h"), Arg.Any<CancellationToken>())
            .Returns([new CoinMarket { Id = "bitcoin" }]);
        (await InvokeAsync("screen_coins", new()
        {
            ["category"] = null,
            ["marketCapMin"] = 1000m,
            ["marketCapMax"] = null,
            ["volumeMin"] = null,
            ["priceChange24hMin"] = 5m,
            ["priceChange24hMax"] = null,
        })).ShouldContain("bitcoin");
    }

    [Fact]
    public async Task wallet_tools()
    {
        _gecko.Onchain.GetWalletBalancesAsync("0xw", Arg.Any<IReadOnlyList<string>>(), Arg.Any<WalletBalancesOptions?>(), Arg.Any<CancellationToken>())
            .Returns(JsonSerializer.Deserialize<WalletBalances>("""{"attributes":{"balances":[{"symbol":"WBTC"}]}}""")!);
        _gecko.Onchain.GetWalletPnlAsync("0xw", Arg.Any<IReadOnlyList<string>>(), Arg.Any<WalletPnlOptions?>(), Arg.Any<CancellationToken>())
            .Returns(JsonSerializer.Deserialize<WalletPnl>("""{"attributes":{"token_stats":[{"symbol":"PEPE"}]}}""")!);
        var args = new Dictionary<string, object?> { ["address"] = "0xw", ["networks"] = new[] { "eth" }, ["limit"] = 5 };
        (await InvokeAsync("get_wallet_balances", args)).ShouldContain("WBTC");
        (await InvokeAsync("get_wallet_pnl", args)).ShouldContain("PEPE");
    }
}
