namespace CoinGecko.Api.Models.Onchain;

/// <summary>Common include-list + page options for single-pool lookups.</summary>
public sealed record OnchainPoolOptions
{
    /// <summary>Include net, buy and sell volume breakdowns.</summary>
    public bool IncludeVolumeBreakdown { get; init; }

    /// <summary>Include the pool's token balances and their liquidity in USD.</summary>
    public bool IncludeComposition { get; init; }

    /// <summary>Resources to include (e.g. <c>["base_token","quote_token","dex"]</c>).</summary>
    public IReadOnlyList<string>? Include { get; init; }
}

/// <summary>Options for trending-pools endpoints.</summary>
public sealed record OnchainTrendingPoolsOptions
{
    /// <summary>Include related resources.</summary>
    public IReadOnlyList<string>? Include { get; init; }
    /// <summary>Page (1-indexed).</summary>
    public int Page { get; init; } = 1;
    /// <summary>Trending duration window (<c>"5m"</c>, <c>"1h"</c>, <c>"6h"</c>, <c>"24h"</c>).</summary>
    public string? Duration { get; init; }

    /// <summary>Include GeckoTerminal community data (sentiment votes, suspicious reports).</summary>
    public bool IncludeGtCommunityData { get; init; }
}

/// <summary>Paginated list options for pool endpoints.</summary>
public sealed record OnchainPoolsListOptions
{
    /// <summary>Include related resources.</summary>
    public IReadOnlyList<string>? Include { get; init; }
    /// <summary>Page (1-indexed).</summary>
    public int Page { get; init; } = 1;
    /// <summary>Sort key (e.g. <c>"h24_volume_usd_desc"</c>). Not supported for new pools.</summary>
    public string? Sort { get; init; }

    /// <summary>Include GeckoTerminal community data (sentiment votes, suspicious reports).</summary>
    public bool IncludeGtCommunityData { get; init; }

    /// <summary>Include inactive pools, using the most recent swap. Only applies to pools by token.</summary>
    public bool IncludeInactiveSource { get; init; }
}

/// <summary>Megafilter options (Analyst+). Every filter is optional.</summary>
public sealed record OnchainMegafilterOptions
{
    /// <summary>Filter by network ids.</summary>
    public IReadOnlyList<string>? Networks { get; init; }

    /// <summary>Filter by DEX ids.</summary>
    public IReadOnlyList<string>? Dexes { get; init; }

    /// <summary>Only return pools whose quote token is one of these addresses (max 50).</summary>
    public IReadOnlyList<string>? QuoteTokenAddresses { get; init; }

    /// <summary>Only return pools whose quote token belongs to a preset group, e.g. <c>rwa_stock</c>.</summary>
    public string? QuoteTokenPreset { get; init; }

    /// <summary>Related resources to include: <c>base_token</c>, <c>quote_token</c>, <c>dex</c>, <c>network</c>.</summary>
    public IReadOnlyList<string>? Include { get; init; }

    /// <summary>Sort key, e.g. <c>h6_trending</c> or <c>h24_volume_usd_desc</c>.</summary>
    public string? Sort { get; init; }

    /// <summary>Page number (1-based).</summary>
    public int Page { get; init; } = 1;

    /// <summary>Checks a pool must pass: <c>no_honeypot</c>, <c>good_gt_score</c>, <c>on_coingecko</c>, <c>has_social</c>.</summary>
    public IReadOnlyList<string>? Checks { get; init; }

    /// <summary>With the <c>no_honeypot</c> check, also return tokens whose honeypot status is unknown.</summary>
    public bool IncludeUnknownHoneypotTokens { get; init; }

    /// <summary>Minimum fully diluted value in USD.</summary>
    public decimal? FdvUsdMin { get; init; }

    /// <summary>Maximum fully diluted value in USD.</summary>
    public decimal? FdvUsdMax { get; init; }

    /// <summary>Minimum reserve in USD.</summary>
    public decimal? ReserveInUsdMin { get; init; }

    /// <summary>Maximum reserve in USD.</summary>
    public decimal? ReserveInUsdMax { get; init; }

    /// <summary>Minimum 24-hour volume in USD.</summary>
    public decimal? H24VolumeUsdMin { get; init; }

    /// <summary>Maximum 24-hour volume in USD.</summary>
    public decimal? H24VolumeUsdMax { get; init; }

    /// <summary>Minimum pool age in hours.</summary>
    public decimal? PoolCreatedHourMin { get; init; }

    /// <summary>Maximum pool age in hours.</summary>
    public decimal? PoolCreatedHourMax { get; init; }

    /// <summary>Minimum transaction count over <see cref="TxCountDuration"/>.</summary>
    public long? TxCountMin { get; init; }

    /// <summary>Maximum transaction count over <see cref="TxCountDuration"/>.</summary>
    public long? TxCountMax { get; init; }

    /// <summary>Window for the preceding bounds: <c>5m</c>, <c>1h</c>, <c>6h</c> or <c>24h</c> (default).</summary>
    public string? TxCountDuration { get; init; }

    /// <summary>Minimum buy count over <see cref="BuysDuration"/>.</summary>
    public long? BuysMin { get; init; }

    /// <summary>Maximum buy count over <see cref="BuysDuration"/>.</summary>
    public long? BuysMax { get; init; }

    /// <summary>Window for the preceding bounds: <c>5m</c>, <c>1h</c>, <c>6h</c> or <c>24h</c> (default).</summary>
    public string? BuysDuration { get; init; }

    /// <summary>Minimum sell count over <see cref="SellsDuration"/>.</summary>
    public long? SellsMin { get; init; }

    /// <summary>Maximum sell count over <see cref="SellsDuration"/>.</summary>
    public long? SellsMax { get; init; }

    /// <summary>Window for the preceding bounds: <c>5m</c>, <c>1h</c>, <c>6h</c> or <c>24h</c> (default).</summary>
    public string? SellsDuration { get; init; }

    /// <summary>Minimum price change percentage over <see cref="PriceChangePercentageDuration"/>.</summary>
    public decimal? PriceChangePercentageMin { get; init; }

    /// <summary>Maximum price change percentage over <see cref="PriceChangePercentageDuration"/>.</summary>
    public decimal? PriceChangePercentageMax { get; init; }

    /// <summary>Window for the preceding bounds: <c>5m</c>, <c>1h</c>, <c>6h</c> or <c>24h</c> (default).</summary>
    public string? PriceChangePercentageDuration { get; init; }

    /// <summary>Minimum buy tax percentage.</summary>
    public decimal? BuyTaxPercentageMin { get; init; }

    /// <summary>Maximum buy tax percentage.</summary>
    public decimal? BuyTaxPercentageMax { get; init; }

    /// <summary>Minimum sell tax percentage.</summary>
    public decimal? SellTaxPercentageMin { get; init; }

    /// <summary>Maximum sell tax percentage.</summary>
    public decimal? SellTaxPercentageMax { get; init; }

    /// <summary>Minimum holder count.</summary>
    public long? HolderCountMin { get; init; }

    /// <summary>Maximum holder count.</summary>
    public long? HolderCountMax { get; init; }

    /// <summary>Minimum share held by the top 10 holders.</summary>
    public decimal? Top10HoldersPercentageMin { get; init; }

    /// <summary>Maximum share held by the top 10 holders.</summary>
    public decimal? Top10HoldersPercentageMax { get; init; }
}

/// <summary>Options for the OHLCV endpoint.</summary>
public sealed record OnchainOhlcvOptions
{
    /// <summary>Periods to aggregate into each candle, e.g. 1, 4 or 12 for hourly candles.</summary>
    public int? Aggregate { get; init; }
    /// <summary>Limit (1–1000).</summary>
    public int? Limit { get; init; }
    /// <summary>Before timestamp (UNIX seconds).</summary>
    public DateTimeOffset? BeforeTimestamp { get; init; }
    /// <summary>Quote currency override (<c>"usd"</c>, <c>"token"</c>).</summary>
    public string? Currency { get; init; }
    /// <summary><c>"base"</c>, <c>"quote"</c> or a token address, to invert the chart. Only applies to pool OHLCV.</summary>
    public string? Token { get; init; }

    /// <summary>Include intervals that had no trades.</summary>
    public bool IncludeEmptyIntervals { get; init; }

    /// <summary>Include inactive pools, using the most recent swap. Only applies to token OHLCV.</summary>
    public bool IncludeInactiveSource { get; init; }
}

/// <summary>Options for the top-holders endpoint.</summary>
public sealed record OnchainTopHoldersOptions
{
    /// <summary>How many top holders to return. Pass an integer (max 50, 40 for Solana) or <c>"max"</c>. Defaults to 10 server-side.</summary>
    public string? Holders { get; init; }
    /// <summary>If true, include average buy price, realized/unrealized PnL, and per-holder transaction counts in the response.</summary>
    public bool? IncludePnlDetails { get; init; }
}

/// <summary>Timeframe granularity for OHLCV.</summary>
public enum OnchainTimeframe
{
    /// <summary>Daily bars.</summary>
    Day,
    /// <summary>Hourly bars.</summary>
    Hour,
    /// <summary>Minute bars.</summary>
    Minute,
    /// <summary>Second bars.</summary>
    Second,
}

/// <summary>Options for the token endpoints.</summary>
public sealed record OnchainTokenOptions
{
    /// <summary>Related resources to include: <c>top_pools</c>.</summary>
    public IReadOnlyList<string>? Include { get; init; }

    /// <summary>Include pool composition for the included pools.</summary>
    public bool IncludeComposition { get; init; }

    /// <summary>Include tokens whose pools are inactive, using the most recent swap.</summary>
    public bool IncludeInactiveSource { get; init; }
}

/// <summary>Options for the pool and token trade endpoints.</summary>
public sealed record OnchainTradesOptions
{
    /// <summary>Only return trades above this volume in USD.</summary>
    public decimal? MinVolumeUsd { get; init; }

    /// <summary><c>base</c> (default), <c>quote</c> or a token address, to invert the trade. Only applies to pool trades.</summary>
    public string? Token { get; init; }

    /// <summary>Lookback: <c>1d</c> (default), <c>7d</c> or <c>30d</c>. Requires Analyst; ignored by the range endpoints.</summary>
    public string? TradingPeriod { get; init; }

    /// <summary>Include trades flagged as anomalous.</summary>
    public bool IncludeAnomalous { get; init; }

    /// <summary>Cursor from <see cref="CursorPage{T}.NextCursor"/> of the previous page.</summary>
    public string? Cursor { get; init; }

    /// <summary>Results per page (1–300; requires Analyst).</summary>
    public int? PerPage { get; init; }
}

/// <summary>Options for pool liquidity events.</summary>
public sealed record OnchainLiquidityEventsOptions
{
    /// <summary><c>add</c> or <c>remove</c>; omit for both.</summary>
    public string? Kind { get; init; }

    /// <summary>Only return events above this volume in USD.</summary>
    public decimal? MinVolumeUsd { get; init; }

    /// <summary>Cursor from <see cref="CursorPage{T}.NextCursor"/> of the previous page.</summary>
    public string? Cursor { get; init; }

    /// <summary>Results per page (1–50; upstream default 20).</summary>
    public int? PerPage { get; init; }
}

/// <summary>Options for wallet token balances.</summary>
public sealed record WalletBalancesOptions
{
    /// <summary><c>value_usd_desc</c> (default) or <c>value_usd_asc</c>.</summary>
    public string? Sort { get; init; }

    /// <summary><c>native</c> or <c>non_native</c>; omit for both.</summary>
    public string? TokenType { get; init; }

    /// <summary>Minimum value of a holding in USD.</summary>
    public decimal? ValueUsdMin { get; init; }

    /// <summary>Minimum total reserve in USD of the holding's token.</summary>
    public decimal? ReserveInUsdMin { get; init; }

    /// <summary>Page number (1-based).</summary>
    public int? Page { get; init; }

    /// <summary>Results per page (1–100). Upstream default: 50.</summary>
    public int? PerPage { get; init; }
}

/// <summary>Options for wallet PnL.</summary>
public sealed record WalletPnlOptions
{
    /// <summary>Sort order of the token stats, e.g. <c>realized_pnl_usd_desc</c> (default).</summary>
    public string? Sort { get; init; }

    /// <summary>Page number (1-based).</summary>
    public int? Page { get; init; }

    /// <summary>Results per page (1–300). Upstream default: 100.</summary>
    public int? PerPage { get; init; }
}

/// <summary>Options for wallet transfers.</summary>
public sealed record WalletTransfersOptions
{
    /// <summary>Filter by token contract address.</summary>
    public string? Token { get; init; }

    /// <summary>Start of the window. Must be set together with <see cref="To"/>.</summary>
    public DateTimeOffset? From { get; init; }

    /// <summary>End of the window. Must be set together with <see cref="From"/>.</summary>
    public DateTimeOffset? To { get; init; }

    /// <summary><c>in</c> or <c>out</c>, relative to the wallet; omit for both.</summary>
    public string? Direction { get; init; }

    /// <summary>Cursor from <see cref="CursorPage{T}.NextCursor"/> of the previous page.</summary>
    public string? Cursor { get; init; }

    /// <summary>Results per page (1–300).</summary>
    public int? PerPage { get; init; }
}

/// <summary>Options for wallet trades. Without a window, upstream returns the last 7 days; a window can span at most 30 days.</summary>
public sealed record WalletTradesOptions
{
    /// <summary>Filter by token contract address.</summary>
    public string? Token { get; init; }

    /// <summary>Start of the window. Must be set together with <see cref="To"/>.</summary>
    public DateTimeOffset? From { get; init; }

    /// <summary>End of the window. Must be set together with <see cref="From"/>.</summary>
    public DateTimeOffset? To { get; init; }

    /// <summary>Include trades flagged as anomalous.</summary>
    public bool IncludeAnomalous { get; init; }

    /// <summary>Cursor from <see cref="CursorPage{T}.NextCursor"/> of the previous page.</summary>
    public string? Cursor { get; init; }

    /// <summary>Results per page (1–300).</summary>
    public int? PerPage { get; init; }
}
