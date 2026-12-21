using System.Globalization;
using CoinGecko.Api;
using CoinGecko.Api.AiAgentHub.Projections;
using CoinGecko.Api.Models;
using CoinGecko.Api.Models.News;
using CoinGecko.Api.Models.Onchain;

namespace CoinGecko.Api.AiAgentHub;

/// <summary>CoinGecko tool implementations for <see cref="Microsoft.Extensions.AI.AIFunctionFactory"/>.</summary>
public static class CoinGeckoTools
{
    /// <summary>Get current prices for one or more coins in a quote currency. Returns an array of price quotes.</summary>
    /// <param name="gecko">CoinGecko client (do not specify; provided by the host).</param>
    /// <param name="coinIds">CoinGecko coin ids (e.g. <c>["bitcoin","ethereum"]</c>).</param>
    /// <param name="vsCurrency">Quote currency (e.g. <c>"usd"</c>, <c>"eur"</c>).</param>
    public static async Task<CoinPriceQuote[]> GetCoinPrices(
        ICoinGeckoClient gecko,
        IReadOnlyList<string> coinIds,
        string vsCurrency = "usd")
    {
        var prices = await gecko.Simple.GetPriceAsync(new SimplePriceOptions
        {
            Ids = coinIds,
            VsCurrencies = new[] { vsCurrency },
            Include24hrChange = true,
            IncludeMarketCap = true,
        });

        var result = new List<CoinPriceQuote>(coinIds.Count);
        foreach (var id in coinIds)
        {
            if (!prices.TryGetValue(id, out var inner))
            {
                continue;
            }

            if (!inner.TryGetValue(vsCurrency, out var price) || price is null)
            {
                continue;
            }

            inner.TryGetValue($"{vsCurrency}_24h_change", out var change);
            inner.TryGetValue($"{vsCurrency}_market_cap", out var mcap);
            result.Add(new CoinPriceQuote(
                CoinId: id, Symbol: id.ToUpperInvariant(), Name: id, VsCurrency: vsCurrency,
                Price: price.Value, Change24hPercent: change, MarketCap: mcap));
        }
        return result.ToArray();
    }

    /// <summary>Search CoinGecko for coins, exchanges, categories, or NFTs by name/symbol/ticker.</summary>
    /// <param name="gecko">CoinGecko client.</param>
    /// <param name="query">Search terms.</param>
    /// <param name="maxResults">Cap on returned hits.</param>
    public static async Task<CoinSearchHit[]> Search(
        ICoinGeckoClient gecko, string query, int maxResults = 10)
    {
        var r = await gecko.Search.SearchAsync(query);
        var hits = new List<CoinSearchHit>();

        foreach (var c in r.Coins.Take(maxResults))
        {
            hits.Add(new CoinSearchHit("coin", c.Id ?? "", c.Symbol ?? "", c.Name ?? "", c.MarketCapRank));
        }

        foreach (var n in r.Nfts.Take(maxResults - hits.Count))
        {
            if (hits.Count >= maxResults)
            {
                break;
            }

            hits.Add(new CoinSearchHit("nft", n.Id ?? "", n.Symbol ?? "", n.Name ?? "", Rank: null));
        }

        foreach (var e in r.Exchanges.Take(maxResults - hits.Count))
        {
            if (hits.Count >= maxResults)
            {
                break;
            }

            hits.Add(new CoinSearchHit("exchange", e.Id ?? "", "", e.Name ?? "", Rank: null));
        }

        foreach (var cat in r.Categories.Take(maxResults - hits.Count))
        {
            if (hits.Count >= maxResults)
            {
                break;
            }

            hits.Add(new CoinSearchHit("category", cat.Id?.ToString(CultureInfo.InvariantCulture) ?? "", "", cat.Name ?? "", Rank: null));
        }

        return hits.ToArray();
    }

    /// <summary>Get top coins by market cap in a given quote currency.</summary>
    /// <param name="gecko">CoinGecko client.</param>
    /// <param name="vsCurrency">Quote currency (e.g. <c>"usd"</c>).</param>
    /// <param name="limit">Number of rows (1–100).</param>
    public static async Task<MarketSnapshot[]> GetTopMarkets(
        ICoinGeckoClient gecko, string vsCurrency = "usd", int limit = 25)
    {
        var rows = await gecko.Coins.GetMarketsAsync(vsCurrency,
            new CoinMarketsOptions { PerPage = limit, Page = 1 });
        return rows.Select(ToSnapshot).Take(limit).ToArray();
    }

    /// <summary>Get currently trending coins, NFTs, and categories.</summary>
    /// <param name="gecko">CoinGecko client.</param>
    /// <param name="maxItems">Cap on items per section.</param>
    public static async Task<TrendingSummary> GetTrending(
        ICoinGeckoClient gecko, int maxItems = 10)
    {
        var r = await gecko.Trending.GetAsync();
        return new TrendingSummary(
            Coins: r.Coins.Take(maxItems)
                .Select(c => c.Item is null
                    ? null
                    : new TrendingCoinSummary(c.Item.Id ?? "", c.Item.Symbol ?? "", c.Item.Name ?? "", c.Item.MarketCapRank))
                .OfType<TrendingCoinSummary>()
                .ToArray(),
            Nfts: r.Nfts.Take(maxItems)
                .Select(n => new TrendingNftSummary(n.Id ?? "", n.Name ?? "", n.Symbol ?? "", n.FloorPrice24hPercentageChange))
                .ToArray(),
            Categories: r.Categories.Take(maxItems)
                .Select(c => new TrendingCategorySummary(
                    c.Id?.ToString(CultureInfo.InvariantCulture) ?? "", c.Name ?? "", c.MarketCap1hChange))
                .ToArray());
    }

    /// <summary>List coin categories with market data.</summary>
    /// <param name="gecko">CoinGecko client.</param>
    /// <param name="limit">Cap on rows.</param>
    public static async Task<CategorySummary[]> GetCategories(
        ICoinGeckoClient gecko, int limit = 25)
    {
        var rows = await gecko.Categories.GetAsync();
        return rows.Take(limit).Select(c => new CategorySummary(
            Id: c.Id ?? "", Name: c.Name ?? "",
            MarketCapUsd: c.MarketCap, Volume24hUsd: c.Volume24h,
            Change24hPercent: c.MarketCapChange24h)).ToArray();
    }

    /// <summary>Get NFT collection detail by id.</summary>
    /// <param name="gecko">CoinGecko client.</param>
    /// <param name="collectionId">NFT collection id.</param>
    public static async Task<NftSummary> GetNft(
        ICoinGeckoClient gecko, string collectionId)
    {
        var n = await gecko.Nfts.GetAsync(collectionId);
        return new NftSummary(
            Id: n.Id ?? "", Name: n.Name ?? "", Symbol: n.Symbol ?? "",
            AssetPlatformId: n.AssetPlatformId,
            FloorPriceNative: n.FloorPrice is not null && n.FloorPrice.TryGetValue("native_currency", out var f) ? f : null,
            FloorPriceUsd: n.FloorPrice is not null && n.FloorPrice.TryGetValue("usd", out var fu) ? fu : null,
            MarketCapUsd: n.MarketCap is not null && n.MarketCap.TryGetValue("usd", out var mu) ? mu : null,
            Holders: n.NumberOfUniqueAddresses is { } count ? (long)count : null);
    }

    /// <summary>List derivative tickers.</summary>
    /// <param name="gecko">CoinGecko client.</param>
    /// <param name="limit">Cap on rows.</param>
    public static async Task<DerivativeSummary[]> GetDerivatives(
        ICoinGeckoClient gecko, int limit = 25)
    {
        var rows = await gecko.Derivatives.GetTickersAsync(new DerivativeTickersOptions { PerPage = Math.Clamp(limit, 1, 250) });
        return rows.Take(limit).Select(d => new DerivativeSummary(
            Market: d.Market ?? "", Symbol: d.Symbol ?? "",
            Price: d.Price, Change24hPercent: d.PricePercentageChange24h,
            FundingRate: d.FundingRate, Volume24hUsd: d.Volume24h)).ToArray();
    }

    /// <summary>Search on-chain pools by name / symbol / contract.</summary>
    /// <param name="gecko">CoinGecko client.</param>
    /// <param name="query">Search terms.</param>
    /// <param name="network">Filter to one network (optional).</param>
    /// <param name="limit">Cap on rows.</param>
    public static async Task<OnchainPoolSummary[]> SearchOnchainPools(
        ICoinGeckoClient gecko, string query, string? network = null, int limit = 20)
    {
        var pools = await gecko.Onchain.SearchPoolsAsync(query, network);
        return pools.Take(limit).Select(p => new OnchainPoolSummary(
            Id: p.Id ?? "",
            Name: p.Attributes?.Name ?? "",
            Address: p.Attributes?.Address ?? "",
            NetworkId: null,
            BaseTokenPriceUsd: p.Attributes?.BaseTokenPriceUsd,
            QuoteTokenPriceUsd: p.Attributes?.QuoteTokenPriceUsd,
            ReserveUsd: p.Attributes?.ReserveInUsd,
            Volume24hUsd: p.Attributes?.VolumeUsd?.TryGetValue("h24", out var v24) == true ? v24 : null)).ToArray();
    }

    /// <summary>Get on-chain token prices by contract address.</summary>
    /// <param name="gecko">CoinGecko client.</param>
    /// <param name="network">Network id (e.g. <c>"eth"</c>).</param>
    /// <param name="contractAddresses">Contract addresses.</param>
    public static async Task<OnchainTokenPriceQuote[]> GetOnchainTokenPrices(
        ICoinGeckoClient gecko, string network, IReadOnlyList<string> contractAddresses)
    {
        var r = await gecko.Onchain.GetTokenPriceAsync(network, contractAddresses, options: null);
        var prices = r.Attributes?.TokenPrices;
        if (prices is null)
        {
            return Array.Empty<OnchainTokenPriceQuote>();
        }

        return prices
            .Where(kvp => kvp.Value.HasValue)
            .Select(kvp => new OnchainTokenPriceQuote(
                NetworkId: network, Address: kvp.Key, PriceUsd: kvp.Value!.Value))
            .ToArray();
    }

    /// <summary>Fetch crypto news (and optionally guides) aggregated from 100+ publishers. Requires Analyst+ plan.</summary>
    /// <param name="gecko">CoinGecko client.</param>
    /// <param name="coinId">Filter to articles referencing this CoinGecko coin id (optional). When set, both news and guides are returned by default.</param>
    /// <param name="language">Language code (e.g. <c>"en"</c>, <c>"ja"</c>). Defaults server-side to <c>"en"</c>.</param>
    /// <param name="maxArticles">Cap on rows (1-20).</param>
    public static async Task<NewsSummary[]> GetCryptoNews(
        ICoinGeckoClient gecko, string? coinId = null, string? language = null, int maxArticles = 10)
    {
        var perPage = Math.Clamp(maxArticles, 1, 20);
        var articles = await gecko.News.GetNewsAsync(new NewsOptions
        {
            CoinId = coinId,
            Language = language,
            PerPage = perPage,
        });
        return articles.Take(maxArticles).Select(a => new NewsSummary(
            Title: a.Title ?? "",
            Url: a.Url ?? "",
            Author: a.Author,
            PostedAt: a.PostedAt,
            SourceName: a.SourceName,
            Type: a.Type ?? "news",
            RelatedCoinIds: a.RelatedCoinIds)).ToArray();
    }

    /// <summary>Fetch the top wallet holders for an on-chain token, optionally with realized/unrealized PnL. Requires Analyst+ plan.</summary>
    /// <param name="gecko">CoinGecko client.</param>
    /// <param name="network">Network id (e.g. <c>"eth"</c>, <c>"base"</c>).</param>
    /// <param name="tokenAddress">Token contract address.</param>
    /// <param name="topN">How many top holders to return (1-50; 1-40 on Solana).</param>
    /// <param name="includePnl">Include average buy price and realized/unrealized PnL per holder.</param>
    public static async Task<TopHolderSummary[]> GetTopTokenHolders(
        ICoinGeckoClient gecko, string network, string tokenAddress, int topN = 10, bool includePnl = false)
    {
        var capped = Math.Clamp(topN, 1, 50);
        var resp = await gecko.Onchain.GetTopHoldersAsync(network, tokenAddress, new OnchainTopHoldersOptions
        {
            Holders = capped.ToString(CultureInfo.InvariantCulture),
            IncludePnlDetails = includePnl ? true : null,
        });
        var holders = resp.Attributes?.Holders;
        if (holders is null)
        {
            return Array.Empty<TopHolderSummary>();
        }

        return holders.Select(h => new TopHolderSummary(
            Rank: h.Rank,
            Address: h.Address ?? "",
            Label: h.Label,
            Amount: h.Amount,
            Percentage: h.Percentage,
            ValueUsd: h.Value,
            AverageBuyPriceUsd: h.AverageBuyPriceUsd,
            UnrealizedPnlUsd: h.UnrealizedPnlUsd,
            RealizedPnlUsd: h.RealizedPnlUsd)).ToArray();
    }

    /// <summary>Fetch AI-generated coin insights. Requires Analyst+ plan.</summary>
    /// <param name="gecko">CoinGecko client.</param>
    /// <param name="coinId">Only return insights about this coin (optional).</param>
    /// <param name="maxItems">Cap on rows (1-20).</param>
    public static async Task<InsightSummary[]> GetCoinInsights(
        ICoinGeckoClient gecko, string? coinId = null, int maxItems = 10)
    {
        var rows = await gecko.News.GetInsightsAsync(new InsightsOptions { CoinId = coinId, PerPage = Math.Clamp(maxItems, 1, 20) });
        return rows.Select(i => new InsightSummary(i.Title ?? "", i.Description ?? "", i.PostedAt, i.RelatedCoinIds)).ToArray();
    }

    /// <summary>Get the current Fear &amp; Greed index with the 24h moves of the whole market.</summary>
    /// <param name="gecko">CoinGecko client.</param>
    public static async Task<MarketSentiment> GetMarketSentiment(ICoinGeckoClient gecko)
    {
        var g = await gecko.Global.GetAsync();
        return new MarketSentiment(
            g.FearAndGreedIndex?.Value, g.FearAndGreedIndex?.Sentiment,
            g.MarketCapChangePercentage24hUsd, g.VolumeChangePercentage24hUsd);
    }

    /// <summary>List tokenized real-world assets by market cap.</summary>
    /// <param name="gecko">CoinGecko client.</param>
    /// <param name="assetType"><c>"stock"</c>, <c>"commodity"</c> or <c>"etf"</c> (optional).</param>
    /// <param name="limit">Cap on rows (1-250).</param>
    public static async Task<RwaSummary[]> GetRwaMarkets(
        ICoinGeckoClient gecko, string? assetType = null, int limit = 25)
    {
        var rows = await gecko.Rwas.GetMarketsAsync(new RwaMarketsOptions { AssetType = assetType, PerPage = Math.Clamp(limit, 1, 250) });
        return rows.Select(r => new RwaSummary(
            r.Id ?? "", r.Symbol ?? "", r.Name ?? "", r.AssetType,
            r.TokenizedMarketData?.CurrentPrice, r.TokenizedMarketData?.PriceChangePercentage24h,
            r.TokenizedMarketData?.MarketCap, r.TokenizedMarketData?.TotalVolume)).ToArray();
    }

    /// <summary>List the public companies or governments holding a coin.</summary>
    /// <param name="gecko">CoinGecko client.</param>
    /// <param name="coinId">Coin id, e.g. <c>"bitcoin"</c>.</param>
    /// <param name="governments">List governments instead of companies.</param>
    /// <param name="limit">Cap on rows (1-250).</param>
    public static async Task<TreasuryHolderSummary[]> GetTreasuryHolders(
        ICoinGeckoClient gecko, string coinId, bool governments = false, int limit = 25)
    {
        var holdings = await gecko.Treasury.GetHoldingsByCoinAsync(
            governments ? TreasuryEntityType.Government : TreasuryEntityType.Company,
            coinId,
            new PublicTreasuryOptions { PerPage = Math.Clamp(limit, 1, 250) });
        return holdings.Entities.Select(c => new TreasuryHolderSummary(
            c.Name ?? "", c.Symbol, c.Country, c.TotalHoldings, c.TotalCurrentValueUsd, c.PercentageOfTotalSupply)).ToArray();
    }

    /// <summary>List assets by derivatives open interest. Requires Analyst+ plan.</summary>
    /// <param name="gecko">CoinGecko client.</param>
    /// <param name="coinIds">Only return these coins (optional).</param>
    /// <param name="limit">Cap on rows (1-250).</param>
    public static async Task<DerivativeUnderlyingSummary[]> GetDerivativesOverview(
        ICoinGeckoClient gecko, IReadOnlyList<string>? coinIds = null, int limit = 25)
    {
        var rows = await gecko.Derivatives.GetUnderlyingsAsync(new DerivativeUnderlyingsOptions { CoinIds = coinIds, PerPage = Math.Clamp(limit, 1, 250) });
        return rows.Select(u => new DerivativeUnderlyingSummary(
            u.Id ?? "", u.Symbol ?? "", u.Name ?? "", u.CurrentPrice, u.PriceChangePercentage24h,
            u.OpenInterest, u.OpenInterestChangePercentage24h, u.FundingRate, u.TotalVolume)).ToArray();
    }

    /// <summary>Screen coins by USD market metrics. Requires Analyst+ plan.</summary>
    /// <param name="gecko">CoinGecko client.</param>
    /// <param name="category">Category id (optional).</param>
    /// <param name="marketCapMin">Minimum market cap in USD.</param>
    /// <param name="marketCapMax">Maximum market cap in USD.</param>
    /// <param name="volumeMin">Minimum 24h volume in USD.</param>
    /// <param name="priceChange24hMin">Minimum 24h price change percentage.</param>
    /// <param name="priceChange24hMax">Maximum 24h price change percentage.</param>
    public static async Task<MarketSnapshot[]> ScreenCoins(
        ICoinGeckoClient gecko,
        string? category = null,
        decimal? marketCapMin = null,
        decimal? marketCapMax = null,
        decimal? volumeMin = null,
        decimal? priceChange24hMin = null,
        decimal? priceChange24hMax = null)
    {
        var rows = await gecko.Coins.GetMegafilterAsync("usd", new CoinMegafilterOptions
        {
            Category = category,
            MarketCapUsdMin = marketCapMin,
            MarketCapUsdMax = marketCapMax,
            VolumeUsdMin = volumeMin,
            PriceChangePercentageMin = priceChange24hMin,
            PriceChangePercentageMax = priceChange24hMax,
            PriceChangePercentageDuration = priceChange24hMin is null && priceChange24hMax is null ? null : "24h",
        });
        return rows.Select(ToSnapshot).ToArray();
    }

    /// <summary>Get the token balances of a wallet. Requires Analyst+ plan.</summary>
    /// <param name="gecko">CoinGecko client.</param>
    /// <param name="address">Wallet address.</param>
    /// <param name="networks">Network ids, e.g. <c>["eth","base"]</c>.</param>
    /// <param name="limit">Cap on holdings (1-100).</param>
    public static async Task<WalletBalanceSummary> GetWalletBalances(
        ICoinGeckoClient gecko, string address, IReadOnlyList<string> networks, int limit = 25)
    {
        var resp = await gecko.Onchain.GetWalletBalancesAsync(address, networks, new WalletBalancesOptions { PerPage = Math.Clamp(limit, 1, 100) });
        var a = resp.Attributes;
        return new WalletBalanceSummary(address, a?.TotalValueUsd, (a?.Balances ?? []).Select(b => new WalletHoldingSummary(
            b.Network ?? "", b.Address, b.Symbol ?? "", b.Name ?? "", b.Balance, b.ValueUsd, b.H24PriceChangePercentage)).ToArray());
    }

    /// <summary>Get the realized and unrealized PnL of a wallet. Requires Analyst+ plan.</summary>
    /// <param name="gecko">CoinGecko client.</param>
    /// <param name="address">Wallet address.</param>
    /// <param name="networks">Network ids, e.g. <c>["eth","base"]</c>.</param>
    /// <param name="limit">Cap on tokens (1-300).</param>
    public static async Task<WalletPnlSummary> GetWalletPnl(
        ICoinGeckoClient gecko, string address, IReadOnlyList<string> networks, int limit = 25)
    {
        var resp = await gecko.Onchain.GetWalletPnlAsync(address, networks, new WalletPnlOptions { PerPage = Math.Clamp(limit, 1, 300) });
        var a = resp.Attributes;
        return new WalletPnlSummary(address, a?.TotalRealizedPnlUsd, a?.TotalUnrealizedPnlUsd, (a?.TokenStats ?? []).Select(s => new WalletTokenPnlSummary(
            s.Network ?? "", s.Address, s.Symbol ?? "", s.RealizedPnlUsd, s.UnrealizedPnlUsd, s.AverageBuyPriceUsd, s.AverageSellPriceUsd)).ToArray());
    }

    private static MarketSnapshot ToSnapshot(CoinMarket m) => new(
        Rank: m.MarketCapRank,
        CoinId: m.Id ?? "",
        Symbol: (m.Symbol ?? "").ToUpperInvariant(),
        Name: m.Name ?? "",
        Price: m.CurrentPrice,
        Change24hPercent: m.PriceChangePercentage24h,
        MarketCap: m.MarketCap,
        Volume24h: m.TotalVolume);
}
