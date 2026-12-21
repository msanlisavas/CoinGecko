using System.Text.Json.Serialization;
using CoinGecko.Api.Serialization;

namespace CoinGecko.Api.Models;

/// <summary>An asset underlying at least one derivatives contract.</summary>
public sealed class DerivativeUnderlyingListItem
{
    /// <summary>Underlying asset ID (coin ID or RWA ID).</summary>
    [JsonPropertyName("id")] public string? Id { get; init; }

    /// <summary>Underlying asset symbol.</summary>
    [JsonPropertyName("symbol")] public string? Symbol { get; init; }

    /// <summary>Underlying asset name.</summary>
    [JsonPropertyName("name")] public string? Name { get; init; }

    /// <summary>Underlying asset type. One of <c>coin</c>, <c>rwa</c>.</summary>
    [JsonPropertyName("underlying_type")] public string? UnderlyingType { get; init; }
}

/// <summary>Aggregated derivatives data for one underlying asset.</summary>
public sealed class DerivativeUnderlying
{
    /// <summary>Underlying asset ID (coin ID or RWA ID).</summary>
    [JsonPropertyName("id")] public string? Id { get; init; }

    /// <summary>Underlying asset symbol.</summary>
    [JsonPropertyName("symbol")] public string? Symbol { get; init; }

    /// <summary>Underlying asset name.</summary>
    [JsonPropertyName("name")] public string? Name { get; init; }

    /// <summary>Underlying asset type. One of <c>coin</c>, <c>rwa</c>.</summary>
    [JsonPropertyName("underlying_type")] public string? UnderlyingType { get; init; }

    /// <summary>Underlying asset price in USD.</summary>
    [JsonPropertyName("current_price")] public decimal? CurrentPrice { get; init; }

    /// <summary>Underlying asset 24-hour price change percentage.</summary>
    [JsonPropertyName("price_change_percentage_24h")] public decimal? PriceChangePercentage24h { get; init; }

    /// <summary>Derivative open interest in USD.</summary>
    [JsonPropertyName("open_interest")] public decimal? OpenInterest { get; init; }

    /// <summary>Derivative 1-hour open interest change percentage.</summary>
    [JsonPropertyName("open_interest_change_percentage_1h")] public decimal? OpenInterestChangePercentage1h { get; init; }

    /// <summary>Derivative 24-hour open interest change percentage.</summary>
    [JsonPropertyName("open_interest_change_percentage_24h")] public decimal? OpenInterestChangePercentage24h { get; init; }

    /// <summary>Derivative funding rate.</summary>
    [JsonPropertyName("funding_rate")] public decimal? FundingRate { get; init; }

    /// <summary>Derivative total trading volume in USD.</summary>
    [JsonPropertyName("total_volume")] public decimal? TotalVolume { get; init; }
}

/// <summary>Estimated liquidation heatmap for a USDT perpetual contract (beta upstream).</summary>
public sealed class LiquidationHeatmap
{
    /// <summary>Derivatives exchange ID.</summary>
    [JsonPropertyName("exchange_id")] public string? ExchangeId { get; init; }

    /// <summary>Coin ID.</summary>
    [JsonPropertyName("coin_id")] public string? CoinId { get; init; }

    /// <summary>Liquidation model. One of <c>a</c>, <c>b</c>.</summary>
    [JsonPropertyName("model")] public string? Model { get; init; }

    /// <summary>Time range. One of <c>12h</c>, <c>24h</c>, <c>3d</c>, <c>7d</c>, <c>30d</c>.</summary>
    [JsonPropertyName("duration")] public string? Duration { get; init; }

    /// <summary>Time the exchange data runs up to, UNIX timestamp in milliseconds.</summary>
    [JsonConverter(typeof(UnixMillisecondsConverter))]
    [JsonPropertyName("updated_at")] public DateTimeOffset? UpdatedAt { get; init; }

    /// <summary>Width of each time column in milliseconds.</summary>
    [JsonPropertyName("interval_ms")] public long? IntervalMs { get; init; }

    /// <summary>Middle price of each price level in USDT, lowest first.</summary>
    [JsonPropertyName("price_levels")] public IReadOnlyList<decimal>? PriceLevels { get; init; }

    /// <summary>Estimated liquidations as [from_ms, to_ms, price, value] runs: from_ms and to_ms are when the run starts and ends, UNIX timestamps in milliseconds; price is one of price_levels; value runs from 0 to 1 relative to the largest value. Each run covers neighbouring columns where the value stays the same. Empty cells are left out.</summary>
    [JsonPropertyName("runs")] public IReadOnlyList<LiquidationRun>? Runs { get; init; }

    /// <summary>Price candles as [timestamp, open, high, low, close], one per column. timestamp is the column's start time, UNIX timestamp in milliseconds.</summary>
    [JsonPropertyName("candles")] public IReadOnlyList<CoinOhlc>? Candles { get; init; }
}

/// <summary>Estimated open liquidation levels for a USDT perpetual contract (beta upstream).</summary>
public sealed class LiquidationMap
{
    /// <summary>Derivatives exchange ID.</summary>
    [JsonPropertyName("exchange_id")] public string? ExchangeId { get; init; }

    /// <summary>Coin ID.</summary>
    [JsonPropertyName("coin_id")] public string? CoinId { get; init; }

    /// <summary>Liquidation model. One of <c>a</c>, <c>b</c>.</summary>
    [JsonPropertyName("model")] public string? Model { get; init; }

    /// <summary>Time range. One of <c>12h</c>, <c>24h</c>, <c>3d</c>, <c>7d</c>, <c>30d</c>.</summary>
    [JsonPropertyName("duration")] public string? Duration { get; init; }

    /// <summary>Time the exchange data runs up to, UNIX timestamp in milliseconds.</summary>
    [JsonConverter(typeof(UnixMillisecondsConverter))]
    [JsonPropertyName("updated_at")] public DateTimeOffset? UpdatedAt { get; init; }

    /// <summary>Last price of the contract on this exchange in USDT.</summary>
    [JsonPropertyName("current_price")] public decimal? CurrentPrice { get; init; }

    /// <summary>Estimated liquidation levels still open, highest price first.</summary>
    [JsonPropertyName("levels")] public IReadOnlyList<LiquidationLevel>? Levels { get; init; }
}

/// <summary>One estimated liquidation level: a single price, side and leverage.</summary>
public sealed class LiquidationLevel
{
    /// <summary>Liquidation price in USDT.</summary>
    [JsonPropertyName("price")] public decimal? Price { get; init; }

    /// <summary>Side that would be liquidated. One of <c>long</c>, <c>short</c>.</summary>
    [JsonPropertyName("side")] public string? Side { get; init; }

    /// <summary>Assumed leverage.</summary>
    [JsonPropertyName("leverage")] public int? Leverage { get; init; }

    /// <summary>Relative size from 0 to 1, on the same scale as the heatmap for the same exchange, coin, model and duration.</summary>
    [JsonPropertyName("value")] public decimal? Value { get; init; }
}

/// <summary>A contract traded on one derivatives exchange.</summary>
public sealed class DerivativeExchangeTicker
{
    /// <summary>Derivative ticker symbol.</summary>
    [JsonPropertyName("symbol")] public string? Symbol { get; init; }

    /// <summary>Derivative base asset.</summary>
    [JsonPropertyName("base")] public string? Base { get; init; }

    /// <summary>Derivative target asset.</summary>
    [JsonPropertyName("target")] public string? Target { get; init; }

    /// <summary>Derivative base asset coin ID.</summary>
    [JsonPropertyName("coin_id")] public string? CoinId { get; init; }

    /// <summary>Derivative target asset coin ID.</summary>
    [JsonPropertyName("target_coin_id")] public string? TargetCoinId { get; init; }

    /// <summary>Derivative reference asset RWA ID.</summary>
    [JsonPropertyName("rwa_id")] public string? RwaId { get; init; }

    /// <summary>Derivative trade URL.</summary>
    [JsonPropertyName("trade_url")] public string? TradeUrl { get; init; }

    /// <summary>Derivative contract type.</summary>
    [JsonPropertyName("contract_type")] public string? ContractType { get; init; }

    /// <summary>Derivative last price.</summary>
    [JsonPropertyName("last")] public decimal? Last { get; init; }

    /// <summary>Derivative price percentage change in 24 hours.</summary>
    [JsonPropertyName("h24_percentage_change")] public decimal? H24PercentageChange { get; init; }

    /// <summary>Derivative underlying asset price.</summary>
    [JsonPropertyName("index")] public decimal? Index { get; init; }

    /// <summary>Difference of derivative price and index price in percentage.</summary>
    [JsonPropertyName("index_basis_percentage")] public decimal? IndexBasisPercentage { get; init; }

    /// <summary>Derivative bid-ask spread.</summary>
    [JsonPropertyName("bid_ask_spread")] public decimal? BidAskSpread { get; init; }

    /// <summary>Derivative funding rate.</summary>
    [JsonPropertyName("funding_rate")] public decimal? FundingRate { get; init; }

    /// <summary>Derivative open interest in USD.</summary>
    [JsonPropertyName("open_interest_usd")] public decimal? OpenInterestUsd { get; init; }

    /// <summary>Derivative volume in 24 hours.</summary>
    [JsonPropertyName("h24_volume")] public decimal? H24Volume { get; init; }

    /// <summary>Derivative converted volume.</summary>
    [JsonPropertyName("converted_volume")] public IReadOnlyDictionary<string, decimal?>? ConvertedVolume { get; init; }

    /// <summary>Derivative converted last price.</summary>
    [JsonPropertyName("converted_last")] public IReadOnlyDictionary<string, decimal?>? ConvertedLast { get; init; }

    /// <summary>Derivative last traded time in UNIX timestamp.</summary>
    [JsonPropertyName("last_traded")] public DateTimeOffset? LastTraded { get; init; }

    /// <summary>Derivative expiry time in UNIX timestamp.</summary>
    [JsonPropertyName("expired_at")] public DateTimeOffset? ExpiredAt { get; init; }
}

/// <summary>A run of neighbouring heatmap cells at one price level that share the same value.</summary>
/// <param name="From">Start of the run (inclusive).</param>
/// <param name="To">End of the run, where the next run at the same price starts.</param>
/// <param name="Price">Price level in USDT.</param>
/// <param name="Value">Relative size from 0 to 1, where 1 is the largest cell in the response. Not a USD amount.</param>
public sealed record LiquidationRun(DateTimeOffset From, DateTimeOffset To, decimal Price, decimal Value);

/// <summary>Query options for the derivatives ticker list.</summary>
public sealed record DerivativeTickersOptions
{
    /// <summary>Filter by coin ids. Results match any of <see cref="CoinIds"/> and <see cref="RwaIds"/>.</summary>
    public IReadOnlyList<string>? CoinIds { get; init; }

    /// <summary>Filter by RWA ids.</summary>
    public IReadOnlyList<string>? RwaIds { get; init; }

    /// <summary>Filter by derivatives exchange ids.</summary>
    public IReadOnlyList<string>? ExchangeIds { get; init; }

    /// <summary><c>perpetual</c> or <c>futures</c>.</summary>
    public string? ContractType { get; init; }

    /// <summary>Sort order: <c>open_interest_desc</c>, <c>open_interest_asc</c>, <c>volume_desc</c> or <c>volume_asc</c>.</summary>
    public string? Order { get; init; }

    /// <summary>Results per page (1–250).</summary>
    public int PerPage { get; init; } = 100;

    /// <summary>Page number (1-based).</summary>
    public int Page { get; init; } = 1;
}

/// <summary>Query options for derivatives underlyings.</summary>
public sealed record DerivativeUnderlyingsOptions
{
    /// <summary>Filter by coin ids.</summary>
    public IReadOnlyList<string>? CoinIds { get; init; }

    /// <summary>Filter by RWA ids.</summary>
    public IReadOnlyList<string>? RwaIds { get; init; }

    /// <summary><c>coin</c> or <c>rwa</c>.</summary>
    public string? UnderlyingType { get; init; }

    /// <summary>Sort order. Upstream default: <c>open_interest_desc</c>.</summary>
    public string? Order { get; init; }

    /// <summary>Results per page (1–250).</summary>
    public int PerPage { get; init; } = 100;

    /// <summary>Page number (1-based).</summary>
    public int Page { get; init; } = 1;
}
