using System.Text.Json.Serialization;

namespace CoinGecko.Api.Models.Onchain;

/// <summary>Simple token-price response.</summary>
public sealed class OnchainTokenPrices
{
    /// <summary>Resource id.</summary>
    [JsonPropertyName("id")] public string? Id { get; init; }
    /// <summary>Resource type.</summary>
    [JsonPropertyName("type")] public string? Type { get; init; }
    /// <summary>Price map attributes.</summary>
    [JsonPropertyName("attributes")] public OnchainTokenPricesAttributes? Attributes { get; init; }
}

/// <summary>Prices keyed by contract address.</summary>
public sealed class OnchainTokenPricesAttributes
{
    /// <summary>Token prices in USD, keyed by contract address, or by <c>network_id:address</c> for the multi-network endpoint.</summary>
    [JsonPropertyName("token_prices")] public IReadOnlyDictionary<string, decimal?>? TokenPrices { get; init; }
    /// <summary>Market cap in USD keyed like <see cref="TokenPrices"/>.</summary>
    [JsonPropertyName("market_cap_usd")] public IReadOnlyDictionary<string, decimal?>? MarketCapUsd { get; init; }
    /// <summary>24hr volume in USD keyed like <see cref="TokenPrices"/>.</summary>
    [JsonPropertyName("h24_volume_usd")] public IReadOnlyDictionary<string, decimal?>? H24VolumeUsd { get; init; }
    /// <summary>24hr price change percentage keyed like <see cref="TokenPrices"/>.</summary>
    [JsonPropertyName("h24_price_change_percentage")] public IReadOnlyDictionary<string, decimal?>? H24PriceChangePercentage { get; init; }
    /// <summary>Total reserve in USD keyed like <see cref="TokenPrices"/>.</summary>
    [JsonPropertyName("total_reserve_in_usd")] public IReadOnlyDictionary<string, decimal?>? TotalReserveInUsd { get; init; }
    /// <summary>Last trade timestamp keyed like <see cref="TokenPrices"/>.</summary>
    [JsonPropertyName("last_trade_timestamp")] public IReadOnlyDictionary<string, long?>? LastTradeTimestamp { get; init; }
}

/// <summary>Options for <c>/simple/networks/{network}/token_price/{addresses}</c>.</summary>
public sealed record OnchainTokenPriceOptions
{
    /// <summary>Include market cap.</summary>
    public bool IncludeMarketCap { get; init; }
    /// <summary>Include 24h volume.</summary>
    public bool Include24hrVol { get; init; }
    /// <summary>Include 24h change.</summary>
    public bool Include24hrPriceChange { get; init; }
    /// <summary>Include total reserve in USD.</summary>
    public bool IncludeTotalReserveInUsd { get; init; }

    /// <summary>Return FDV in place of the market cap when the latter is unavailable.</summary>
    public bool McapFdvFallback { get; init; }

    /// <summary>Include tokens whose pools are inactive, priced from the most recent swap.</summary>
    public bool IncludeInactiveSource { get; init; }
}
