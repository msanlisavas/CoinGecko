namespace CoinGecko.Api.Models;

/// <summary>Options for <c>/coins/markets</c>.</summary>
public sealed record CoinMarketsOptions
{
    /// <summary>Filter to these coin ids.</summary>
    public IReadOnlyList<string>? Ids { get; init; }

    /// <summary>Filter by coin names.</summary>
    public IReadOnlyList<string>? Names { get; init; }

    /// <summary>Filter by coin symbols.</summary>
    public IReadOnlyList<string>? Symbols { get; init; }

    /// <summary>For <see cref="Symbols"/> lookups: <c>top</c> (default) or <c>all</c> matching tokens.</summary>
    public string? IncludeTokens { get; init; }

    /// <summary>Include rehypothecated tokens and return <see cref="CoinMarket.MarketCapRankWithRehypothecated"/>.</summary>
    public bool IncludeRehypothecated { get; init; }
    /// <summary>Filter to a specific category.</summary>
    public string? Category { get; init; }
    /// <summary>Sort order.</summary>
    public CoinMarketsOrder Order { get; init; } = CoinMarketsOrder.MarketCapDesc;
    /// <summary>Items per page (1–250, default 100).</summary>
    public int PerPage { get; init; } = 100;
    /// <summary>Page number (1-indexed).</summary>
    public int Page { get; init; } = 1;
    /// <summary>Include 7d sparkline data.</summary>
    public bool Sparkline { get; init; }
    /// <summary>Percentage-change windows to include in response.</summary>
    public IReadOnlyList<PriceChangeWindow>? PriceChangePercentage { get; init; }
    /// <summary>Response localization language code.</summary>
    public string? Locale { get; init; }
    /// <summary>Decimal precision for price fields.</summary>
    public string? Precision { get; init; }
}

/// <summary>Options for <c>/coins/{id}</c>.</summary>
public sealed record CoinDetailOptions
{
    /// <summary>Include localization data.</summary>
    public bool Localization { get; init; }
    /// <summary>Include embedded top tickers.</summary>
    public bool Tickers { get; init; } = true;
    /// <summary>Include market data.</summary>
    public bool MarketData { get; init; } = true;
    /// <summary>No longer has any effect: CoinGecko stopped returning this section on 28 August 2026.</summary>
    public bool CommunityData { get; init; } = true;
    /// <summary>No longer has any effect: CoinGecko stopped returning this section on 28 August 2026.</summary>
    public bool DeveloperData { get; init; } = true;
    /// <summary>Include sparkline.</summary>
    public bool Sparkline { get; init; }
    /// <summary>Include category detail objects (verbose).</summary>
    public bool IncludeCategoriesDetails { get; init; }
    /// <summary>DEX pair format for embedded tickers.</summary>
    public string? DexPairFormat { get; init; }
}

/// <summary>Options for <c>/coins/{id}/tickers</c>.</summary>
public sealed record CoinTickersOptions
{
    /// <summary>Filter to specific exchange ids.</summary>
    public IReadOnlyList<string>? ExchangeIds { get; init; }
    /// <summary>Include exchange logo in tickers.</summary>
    public bool IncludeExchangeLogo { get; init; }
    /// <summary>Page (1-indexed).</summary>
    public int Page { get; init; } = 1;
    /// <summary>Sort order (e.g. "trust_score_desc").</summary>
    public string? Order { get; init; }
    /// <summary>Include order-book depth.</summary>
    public bool Depth { get; init; }
    /// <summary>DEX pair format override.</summary>
    public string? DexPairFormat { get; init; }
}

/// <summary>Query options for the coin megafilter. All bounds are inclusive and use USD regardless of the target currency.</summary>
public sealed record CoinMegafilterOptions
{
    /// <summary>Sort order, e.g. <c>market_cap_desc</c> (default), <c>fdv_desc</c> or <c>price_change_percentage_24h_desc</c>.</summary>
    public string? Order { get; init; }

    /// <summary>Page number (1-based). Upstream returns up to 20 coins per page.</summary>
    public int Page { get; init; } = 1;

    /// <summary>Include the 7-day sparkline.</summary>
    public bool Sparkline { get; init; }

    /// <summary>Price change windows to include in the response. Does not filter.</summary>
    public IReadOnlyList<PriceChangeWindow>? PriceChangePercentage { get; init; }

    /// <summary>Language, e.g. <c>en</c>.</summary>
    public string? Locale { get; init; }

    /// <summary>Decimal places for price values (<c>full</c> or <c>0</c>–<c>18</c>).</summary>
    public string? Precision { get; init; }

    /// <summary>Include rehypothecated tokens.</summary>
    public bool IncludeRehypothecated { get; init; }

    /// <summary>Filter by category id.</summary>
    public string? Category { get; init; }

    /// <summary>Filter by exchange id.</summary>
    public string? ExchangeId { get; init; }

    /// <summary>Filter by asset platform id. Excludes the platform's native coin.</summary>
    public string? AssetPlatformId { get; init; }

    /// <summary>Window for the price change bounds: <c>1h</c>, <c>24h</c>, <c>7d</c>, <c>14d</c> or <c>30d</c>.</summary>
    public string? PriceChangePercentageDuration { get; init; }

    /// <summary>Minimum market cap in USD.</summary>
    public decimal? MarketCapUsdMin { get; init; }

    /// <summary>Maximum market cap in USD.</summary>
    public decimal? MarketCapUsdMax { get; init; }

    /// <summary>Minimum 24-hour volume in USD.</summary>
    public decimal? VolumeUsdMin { get; init; }

    /// <summary>Maximum 24-hour volume in USD.</summary>
    public decimal? VolumeUsdMax { get; init; }

    /// <summary>Minimum price in USD.</summary>
    public decimal? PriceUsdMin { get; init; }

    /// <summary>Maximum price in USD.</summary>
    public decimal? PriceUsdMax { get; init; }

    /// <summary>Minimum fully diluted valuation in USD.</summary>
    public decimal? FdvUsdMin { get; init; }

    /// <summary>Maximum fully diluted valuation in USD.</summary>
    public decimal? FdvUsdMax { get; init; }

    /// <summary>Minimum market cap to FDV ratio (0–1).</summary>
    public decimal? MarketCapFdvRatioMin { get; init; }

    /// <summary>Maximum market cap to FDV ratio (0–1).</summary>
    public decimal? MarketCapFdvRatioMax { get; init; }

    /// <summary>Minimum price change percentage in USD; requires <see cref="PriceChangePercentageDuration"/>.</summary>
    public decimal? PriceChangePercentageMin { get; init; }

    /// <summary>Maximum price change percentage in USD; requires <see cref="PriceChangePercentageDuration"/>.</summary>
    public decimal? PriceChangePercentageMax { get; init; }
}
