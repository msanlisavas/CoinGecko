using System.Text.Json.Serialization;

namespace CoinGecko.Api.Models;

/// <summary>Supply breakdown for a coin, including the wallets excluded from circulating supply.</summary>
public sealed class CoinSupplyBreakdown
{
    /// <summary>Coin ID.</summary>
    [JsonPropertyName("id")] public string? Id { get; init; }

    /// <summary>Coin symbol.</summary>
    [JsonPropertyName("symbol")] public string? Symbol { get; init; }

    /// <summary>Coin name.</summary>
    [JsonPropertyName("name")] public string? Name { get; init; }

    /// <summary>Supply data.</summary>
    [JsonPropertyName("supply_data")] public CoinSupplyData? SupplyData { get; init; }

    /// <summary>List of non-circulating wallets.</summary>
    [JsonPropertyName("non_circulating_wallets")] public IReadOnlyList<NonCirculatingWallet>? NonCirculatingWallets { get; init; }
}

/// <summary>Supply figures for a coin.</summary>
public sealed class CoinSupplyData
{
    /// <summary>Total supply.</summary>
    [JsonPropertyName("total_supply")] public decimal? TotalSupply { get; init; }

    /// <summary>Circulating supply.</summary>
    [JsonPropertyName("circulating_supply")] public decimal? CirculatingSupply { get; init; }

    /// <summary>Outstanding supply.</summary>
    [JsonPropertyName("outstanding_supply")] public decimal? OutstandingSupply { get; init; }

    /// <summary>Non-circulating supply.</summary>
    [JsonPropertyName("non_circulating_supply")] public decimal? NonCirculatingSupply { get; init; }

    /// <summary>Last updated timestamp in ISO 8601 format.</summary>
    [JsonPropertyName("last_updated")] public DateTimeOffset? LastUpdated { get; init; }
}

/// <summary>A wallet whose balance is excluded from circulating supply.</summary>
public sealed class NonCirculatingWallet
{
    /// <summary>Wallet address.</summary>
    [JsonPropertyName("address")] public string? Address { get; init; }

    /// <summary>Wallet label.</summary>
    [JsonPropertyName("label")] public string? Label { get; init; }

    /// <summary>Wallet balance.</summary>
    [JsonPropertyName("balance")] public decimal? Balance { get; init; }

    /// <summary>Percentage of total supply held by this wallet.</summary>
    [JsonPropertyName("percentage_of_total_supply")] public decimal? PercentageOfTotalSupply { get; init; }

    /// <summary>Indicates an unreliable balance update; when true, circulating supply falls back to the last known-good balance.</summary>
    [JsonPropertyName("anomaly")] public bool? Anomaly { get; init; }

    /// <summary>Last updated timestamp in ISO 8601 format.</summary>
    [JsonPropertyName("last_updated")] public DateTimeOffset? LastUpdated { get; init; }
}
