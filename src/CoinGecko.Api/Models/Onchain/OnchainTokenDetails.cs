using System.Text.Json.Serialization;

namespace CoinGecko.Api.Models.Onchain;

/// <summary>Launchpad (bonding curve) status of a token.</summary>
public sealed class LaunchpadDetails
{
    /// <summary>Graduation percentage.</summary>
    [JsonPropertyName("graduation_percentage")] public decimal? GraduationPercentage { get; init; }

    /// <summary>Completed.</summary>
    [JsonPropertyName("completed")] public bool? Completed { get; init; }

    /// <summary>Completed at.</summary>
    [JsonPropertyName("completed_at")] public DateTimeOffset? CompletedAt { get; init; }

    /// <summary>Migrated destination pool address.</summary>
    [JsonPropertyName("migrated_destination_pool_address")] public string? MigratedDestinationPoolAddress { get; init; }
}

/// <summary>Components of the GeckoTerminal score.</summary>
public sealed class GtScoreDetails
{
    /// <summary>Pool.</summary>
    [JsonPropertyName("pool")] public decimal? Pool { get; init; }

    /// <summary>Transaction.</summary>
    [JsonPropertyName("transaction")] public decimal? Transaction { get; init; }

    /// <summary>Creation.</summary>
    [JsonPropertyName("creation")] public decimal? Creation { get; init; }

    /// <summary>Info.</summary>
    [JsonPropertyName("info")] public decimal? Info { get; init; }

    /// <summary>Holders.</summary>
    [JsonPropertyName("holders")] public decimal? Holders { get; init; }
}

/// <summary>Holder count and distribution of a token.</summary>
public sealed class OnchainTokenHolders
{
    /// <summary>Number of holders.</summary>
    [JsonPropertyName("count")] public long? Count { get; init; }

    /// <summary>Holder distribution percentage (keys vary by chain, e.g. top_10, 11_30, 31_50, rest).</summary>
    [JsonPropertyName("distribution_percentage")] public IReadOnlyDictionary<string, decimal?>? DistributionPercentage { get; init; }

    /// <summary>Last updated timestamp.</summary>
    [JsonPropertyName("last_updated")] public DateTimeOffset? LastUpdated { get; init; }
}
