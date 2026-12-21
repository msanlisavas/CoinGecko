using System.Text.Json;
using System.Text.Json.Serialization;

namespace CoinGecko.Api.Webhooks;

/// <summary>Payload of <c>cg.coin.info.updated</c>.</summary>
public sealed class CoinInfoUpdatedData
{
    /// <summary>Coin id.</summary>
    [JsonPropertyName("id")] public string? Id { get; init; }

    /// <summary>Coin symbol.</summary>
    [JsonPropertyName("symbol")] public string? Symbol { get; init; }

    /// <summary>Coin name.</summary>
    [JsonPropertyName("name")] public string? Name { get; init; }

    /// <summary>What changed.</summary>
    [JsonPropertyName("changes")] public IReadOnlyList<CoinInfoChange> Changes { get; init; } = [];
}

/// <summary>One changed field in <see cref="CoinInfoUpdatedData"/>.</summary>
public sealed class CoinInfoChange
{
    /// <summary>Name of the changed field.</summary>
    [JsonPropertyName("field")] public string? Field { get; init; }

    /// <summary><c>addition</c>, <c>update</c> or <c>removal</c>.</summary>
    [JsonPropertyName("change_type")] public string? ChangeType { get; init; }

    /// <summary>Previous value. Its JSON type depends on <see cref="Field"/>.</summary>
    [JsonPropertyName("old_value")] public JsonElement? OldValue { get; init; }

    /// <summary>New value. Its JSON type depends on <see cref="Field"/>.</summary>
    [JsonPropertyName("new_value")] public JsonElement? NewValue { get; init; }
}

/// <summary>Payload of <c>cg.coin.price.moved</c>.</summary>
public sealed class CoinPriceMovedData
{
    /// <summary>Coin id.</summary>
    [JsonPropertyName("id")] public string? Id { get; init; }

    /// <summary>Coin symbol.</summary>
    [JsonPropertyName("symbol")] public string? Symbol { get; init; }

    /// <summary>Coin name.</summary>
    [JsonPropertyName("name")] public string? Name { get; init; }

    /// <summary>Current price in USD.</summary>
    [JsonPropertyName("current_price")] public decimal? CurrentPrice { get; init; }

    /// <summary>24-hour price change percentage.</summary>
    [JsonPropertyName("price_change_percentage_24h")] public decimal? PriceChangePercentage24h { get; init; }

    /// <summary>24-hour price change in USD.</summary>
    [JsonPropertyName("price_change_24h")] public decimal? PriceChange24h { get; init; }
}

/// <summary>Payload of <c>cg.coin.listed</c>.</summary>
public sealed class CoinListedData
{
    /// <summary>Coin id.</summary>
    [JsonPropertyName("id")] public string? Id { get; init; }

    /// <summary>Coin symbol.</summary>
    [JsonPropertyName("symbol")] public string? Symbol { get; init; }

    /// <summary>Coin name.</summary>
    [JsonPropertyName("name")] public string? Name { get; init; }

    /// <summary>Slug of the coin's page on CoinGecko.</summary>
    [JsonPropertyName("web_slug")] public string? WebSlug { get; init; }

    /// <summary>Coin image URL.</summary>
    [JsonPropertyName("image")] public string? Image { get; init; }

    /// <summary>Contract addresses keyed by asset platform id.</summary>
    [JsonPropertyName("platforms")] public IReadOnlyDictionary<string, string?>? Platforms { get; init; }
}

/// <summary>Payload of <c>cg.coin.exchange.added</c>.</summary>
public sealed class CoinExchangeAddedData
{
    /// <summary>Coin id.</summary>
    [JsonPropertyName("id")] public string? Id { get; init; }

    /// <summary>Coin symbol.</summary>
    [JsonPropertyName("symbol")] public string? Symbol { get; init; }

    /// <summary>Coin name.</summary>
    [JsonPropertyName("name")] public string? Name { get; init; }

    /// <summary>Exchange id.</summary>
    [JsonPropertyName("exchange_id")] public string? ExchangeId { get; init; }

    /// <summary>Exchange name.</summary>
    [JsonPropertyName("exchange_name")] public string? ExchangeName { get; init; }

    /// <summary>The new trading pair.</summary>
    [JsonPropertyName("ticker")] public CoinExchangeAddedTicker? Ticker { get; init; }
}

/// <summary>Trading pair in <see cref="CoinExchangeAddedData"/>.</summary>
public sealed class CoinExchangeAddedTicker
{
    /// <summary>Base asset.</summary>
    [JsonPropertyName("base")] public string? Base { get; init; }

    /// <summary>Target asset.</summary>
    [JsonPropertyName("target")] public string? Target { get; init; }

    /// <summary>Coin id of the base asset.</summary>
    [JsonPropertyName("coin_id")] public string? CoinId { get; init; }

    /// <summary>Coin id of the target asset.</summary>
    [JsonPropertyName("target_coin_id")] public string? TargetCoinId { get; init; }

    /// <summary>Trade URL.</summary>
    [JsonPropertyName("trade_url")] public string? TradeUrl { get; init; }
}

internal sealed class WebhookEnvelope
{
    [JsonPropertyName("event_type")] public string? EventType { get; init; }
    [JsonPropertyName("data")] public JsonElement Data { get; init; }
}
