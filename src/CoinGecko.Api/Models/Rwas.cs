using System.Text.Json.Serialization;

namespace CoinGecko.Api.Models;

/// <summary>A real-world asset (RWA) in the id map.</summary>
public sealed class RwaListItem
{
    /// <summary>RWA ID.</summary>
    [JsonPropertyName("id")] public string? Id { get; init; }

    /// <summary>RWA symbol.</summary>
    [JsonPropertyName("symbol")] public string? Symbol { get; init; }

    /// <summary>RWA name.</summary>
    [JsonPropertyName("name")] public string? Name { get; init; }

    /// <summary>RWA asset type. One of <c>stock</c>, <c>commodity</c>, <c>etf</c>.</summary>
    [JsonPropertyName("asset_type")] public string? AssetType { get; init; }
}

/// <summary>A real-world asset with its aggregated tokenized market data.</summary>
public sealed class RwaMarket
{
    /// <summary>RWA ID.</summary>
    [JsonPropertyName("id")] public string? Id { get; init; }

    /// <summary>RWA symbol.</summary>
    [JsonPropertyName("symbol")] public string? Symbol { get; init; }

    /// <summary>RWA name.</summary>
    [JsonPropertyName("name")] public string? Name { get; init; }

    /// <summary>RWA asset type. One of <c>stock</c>, <c>commodity</c>, <c>etf</c>.</summary>
    [JsonPropertyName("asset_type")] public string? AssetType { get; init; }

    /// <summary>Large image URL of the token with the largest market cap.</summary>
    [JsonPropertyName("image")] public string? Image { get; init; }

    /// <summary>Aggregated tokenized market data.</summary>
    [JsonPropertyName("tokenized_market_data")] public RwaTokenizedMarketData? TokenizedMarketData { get; init; }
}

/// <summary>Aggregated market data across every tokenized version of an RWA. All values are in USD.</summary>
public sealed class RwaTokenizedMarketData
{
    /// <summary>Current price in target currency.</summary>
    [JsonPropertyName("current_price")] public decimal? CurrentPrice { get; init; }

    /// <summary>Market cap in target currency.</summary>
    [JsonPropertyName("market_cap")] public decimal? MarketCap { get; init; }

    /// <summary>Total trading volume in target currency.</summary>
    [JsonPropertyName("total_volume")] public decimal? TotalVolume { get; init; }

    /// <summary>24-hour price high in target currency.</summary>
    [JsonPropertyName("high_24h")] public decimal? High24h { get; init; }

    /// <summary>24-hour price low in target currency.</summary>
    [JsonPropertyName("low_24h")] public decimal? Low24h { get; init; }

    /// <summary>24-hour price change in target currency.</summary>
    [JsonPropertyName("price_change_24h")] public decimal? PriceChange24h { get; init; }

    /// <summary>24-hour price change percentage.</summary>
    [JsonPropertyName("price_change_percentage_24h")] public decimal? PriceChangePercentage24h { get; init; }

    /// <summary>24-hour market cap change in target currency.</summary>
    [JsonPropertyName("market_cap_change_24h")] public decimal? MarketCapChange24h { get; init; }

    /// <summary>24-hour market cap change percentage.</summary>
    [JsonPropertyName("market_cap_change_percentage_24h")] public decimal? MarketCapChangePercentage24h { get; init; }

    /// <summary>Last updated timestamp.</summary>
    [JsonPropertyName("last_updated")] public DateTimeOffset? LastUpdated { get; init; }

    /// <summary>Sparkline price data for the last 7 days.</summary>
    [JsonPropertyName("sparkline_in_7d")] public SparklineIn7d? SparklineIn7d { get; init; }

    /// <summary>1-hour price change percentage in target currency.</summary>
    [JsonPropertyName("price_change_percentage_1h_in_currency")] public decimal? PriceChangePercentage1hInCurrency { get; init; }

    /// <summary>24-hour price change percentage in target currency.</summary>
    [JsonPropertyName("price_change_percentage_24h_in_currency")] public decimal? PriceChangePercentage24hInCurrency { get; init; }

    /// <summary>7-day price change percentage in target currency.</summary>
    [JsonPropertyName("price_change_percentage_7d_in_currency")] public decimal? PriceChangePercentage7dInCurrency { get; init; }

    /// <summary>14-day price change percentage in target currency.</summary>
    [JsonPropertyName("price_change_percentage_14d_in_currency")] public decimal? PriceChangePercentage14dInCurrency { get; init; }

    /// <summary>30-day price change percentage in target currency.</summary>
    [JsonPropertyName("price_change_percentage_30d_in_currency")] public decimal? PriceChangePercentage30dInCurrency { get; init; }

    /// <summary>200-day price change percentage in target currency.</summary>
    [JsonPropertyName("price_change_percentage_200d_in_currency")] public decimal? PriceChangePercentage200dInCurrency { get; init; }

    /// <summary>1-year price change percentage in target currency.</summary>
    [JsonPropertyName("price_change_percentage_1y_in_currency")] public decimal? PriceChangePercentage1yInCurrency { get; init; }
}

/// <summary>Detail for one real-world asset.</summary>
public sealed class Rwa
{
    /// <summary>RWA ID.</summary>
    [JsonPropertyName("id")] public string? Id { get; init; }

    /// <summary>RWA symbol.</summary>
    [JsonPropertyName("symbol")] public string? Symbol { get; init; }

    /// <summary>RWA name.</summary>
    [JsonPropertyName("name")] public string? Name { get; init; }

    /// <summary>RWA asset type. One of <c>stock</c>, <c>commodity</c>, <c>etf</c>.</summary>
    [JsonPropertyName("asset_type")] public string? AssetType { get; init; }

    /// <summary>Image URLs of one of the RWA's tokens.</summary>
    [JsonPropertyName("image")] public CoinImage? Image { get; init; }

    /// <summary>RWA web slug.</summary>
    [JsonPropertyName("web_slug")] public string? WebSlug { get; init; }

    /// <summary>Tokens tracking this RWA.</summary>
    [JsonPropertyName("tokens")] public IReadOnlyList<RwaToken>? Tokens { get; init; }

    /// <summary>Aggregated tokenized market data.</summary>
    [JsonPropertyName("tokenized_market_data")] public RwaTokenizedMarketData? TokenizedMarketData { get; init; }

    /// <summary>Aggregated perpetuals market data.</summary>
    [JsonPropertyName("perps_market_data")] public RwaPerpsMarketData? PerpsMarketData { get; init; }

    /// <summary>Last updated timestamp.</summary>
    [JsonPropertyName("last_updated")] public DateTimeOffset? LastUpdated { get; init; }
}

/// <summary>A tokenized version of an RWA.</summary>
public sealed class RwaToken
{
    /// <summary>Token ID.</summary>
    [JsonPropertyName("id")] public string? Id { get; init; }

    /// <summary>Token symbol.</summary>
    [JsonPropertyName("symbol")] public string? Symbol { get; init; }

    /// <summary>Token name.</summary>
    [JsonPropertyName("name")] public string? Name { get; init; }

    /// <summary>Token asset platform and contract address.</summary>
    [JsonPropertyName("platforms")] public IReadOnlyDictionary<string, string?>? Platforms { get; init; }

    /// <summary>Token issuer details.</summary>
    [JsonPropertyName("issuer_details")] public RwaIssuerListItem? IssuerDetails { get; init; }

    /// <summary>Perpetuals market data of the token.</summary>
    [JsonPropertyName("perps_market_data")] public RwaPerpsMarketData? PerpsMarketData { get; init; }
}

/// <summary>Aggregated perpetuals market data.</summary>
public sealed class RwaPerpsMarketData
{
    /// <summary>24-hour perpetuals trading volume in target currency.</summary>
    [JsonPropertyName("volume_24h")] public decimal? Volume24h { get; init; }

    /// <summary>24-hour perpetuals open interest in target currency.</summary>
    [JsonPropertyName("open_interest_24h")] public decimal? OpenInterest24h { get; init; }
}

/// <summary>An RWA token issuer in the id map.</summary>
public sealed class RwaIssuerListItem
{
    /// <summary>Issuer ID.</summary>
    [JsonPropertyName("id")] public string? Id { get; init; }

    /// <summary>Issuer name.</summary>
    [JsonPropertyName("name")] public string? Name { get; init; }
}

/// <summary>Detail for one RWA token issuer.</summary>
public sealed class RwaIssuer
{
    /// <summary>Issuer ID.</summary>
    [JsonPropertyName("id")] public string? Id { get; init; }

    /// <summary>Issuer name.</summary>
    [JsonPropertyName("name")] public string? Name { get; init; }

    /// <summary>Issuer market cap in USD.</summary>
    [JsonPropertyName("market_cap")] public decimal? MarketCap { get; init; }

    /// <summary>24-hour issuer market cap change in USD.</summary>
    [JsonPropertyName("market_cap_change_24h")] public decimal? MarketCapChange24h { get; init; }

    /// <summary>24-hour issuer trading volume in USD.</summary>
    [JsonPropertyName("volume_24h")] public decimal? Volume24h { get; init; }

    /// <summary>Issuer image URLs.</summary>
    [JsonPropertyName("image")] public CoinImage? Image { get; init; }

    /// <summary>Tokens issued by this issuer.</summary>
    [JsonPropertyName("tokens")] public IReadOnlyList<RwaIssuerToken>? Tokens { get; init; }

    /// <summary>Issuer last updated timestamp.</summary>
    [JsonPropertyName("updated_at")] public DateTimeOffset? UpdatedAt { get; init; }
}

/// <summary>A token issued by an RWA issuer.</summary>
public sealed class RwaIssuerToken
{
    /// <summary>Token ID.</summary>
    [JsonPropertyName("id")] public string? Id { get; init; }

    /// <summary>Token symbol.</summary>
    [JsonPropertyName("symbol")] public string? Symbol { get; init; }

    /// <summary>Token name.</summary>
    [JsonPropertyName("name")] public string? Name { get; init; }

    /// <summary>Token asset platform and contract address.</summary>
    [JsonPropertyName("platforms")] public IReadOnlyDictionary<string, string?>? Platforms { get; init; }
}

/// <summary>Historical chart data for one RWA. Values are in USD and reflect the aggregated onchain tokenized market.</summary>
public sealed class RwaMarketChart
{
    /// <summary>Tokenized price series.</summary>
    [JsonPropertyName("tokenized_prices")] public IReadOnlyList<TimestampedValue> TokenizedPrices { get; init; } = Array.Empty<TimestampedValue>();

    /// <summary>Tokenized market cap series.</summary>
    [JsonPropertyName("tokenized_market_caps")] public IReadOnlyList<TimestampedValue> TokenizedMarketCaps { get; init; } = Array.Empty<TimestampedValue>();

    /// <summary>Tokenized 24-hour volume series.</summary>
    [JsonPropertyName("tokenized_total_volumes")] public IReadOnlyList<TimestampedValue> TokenizedTotalVolumes { get; init; } = Array.Empty<TimestampedValue>();
}

/// <summary>Tickers for the tokenized versions of an RWA.</summary>
public sealed class RwaTickers
{
    /// <summary>RWA name.</summary>
    [JsonPropertyName("name")] public string? Name { get; init; }

    /// <summary>Tickers on this page (up to 100).</summary>
    [JsonPropertyName("tickers")] public IReadOnlyList<Ticker> Tickers { get; init; } = Array.Empty<Ticker>();
}

/// <summary>Query options for <c>/rwas/markets</c>.</summary>
public sealed record RwaMarketsOptions
{
    /// <summary>Filter by asset type: <c>stock</c>, <c>commodity</c> or <c>etf</c>.</summary>
    public string? AssetType { get; init; }

    /// <summary>Filter by RWA ids.</summary>
    public IReadOnlyList<string>? Ids { get; init; }

    /// <summary>Filter by RWA names.</summary>
    public IReadOnlyList<string>? Names { get; init; }

    /// <summary>Filter by RWA symbols.</summary>
    public IReadOnlyList<string>? Symbols { get; init; }

    /// <summary>Filter by issuer id.</summary>
    public string? Issuer { get; init; }

    /// <summary>Include RWAs that have no tokenized version.</summary>
    public bool IncludeNonTokenized { get; init; }

    /// <summary>Sort order.</summary>
    public CoinMarketsOrder Order { get; init; } = CoinMarketsOrder.MarketCapDesc;

    /// <summary>Results per page (1–250).</summary>
    public int PerPage { get; init; } = 100;

    /// <summary>Page number (1-based).</summary>
    public int Page { get; init; } = 1;

    /// <summary>Include the 7-day sparkline.</summary>
    public bool Sparkline { get; init; }

    /// <summary>Price change windows to include.</summary>
    public IReadOnlyList<PriceChangeWindow>? PriceChangePercentage { get; init; }

    /// <summary>Decimal places for price values (<c>full</c> or <c>0</c>–<c>18</c>).</summary>
    public string? Precision { get; init; }
}

/// <summary>Query options for <c>/rwas/{id}</c>. Upstream omits each section unless it is requested.</summary>
public sealed record RwaDetailOptions
{
    /// <summary>Include the 7-day sparkline.</summary>
    public bool Sparkline { get; init; }

    /// <summary>Include the tokenized versions.</summary>
    public bool Tokens { get; init; }

    /// <summary>Include tokenized market data.</summary>
    public bool TokenizedMarketData { get; init; }

    /// <summary>Include perpetuals market data.</summary>
    public bool PerpsMarketData { get; init; }
}

/// <summary>Query options for <c>/rwas/{id}/tickers</c>.</summary>
public sealed record RwaTickersOptions
{
    /// <summary>Filter by issuer ids.</summary>
    public IReadOnlyList<string>? IssuerIds { get; init; }

    /// <summary>Filter by exchange ids.</summary>
    public IReadOnlyList<string>? ExchangeIds { get; init; }

    /// <summary>Page number (1-based).</summary>
    public int Page { get; init; } = 1;

    /// <summary>Sort order, e.g. <c>volume_desc</c> (default).</summary>
    public string? Order { get; init; }

    /// <summary>Include 2% orderbook depth.</summary>
    public bool Depth { get; init; }

    /// <summary><c>contract_address</c> (default) or <c>symbol</c>.</summary>
    public string? DexPairFormat { get; init; }
}
