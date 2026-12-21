using System.Text.Json.Serialization;

namespace CoinGecko.Api.Models.Onchain;

/// <summary>Historical DEX activity of a network.</summary>
public sealed class NetworkStatsChart
{
    /// <summary>Resource id.</summary>
    [JsonPropertyName("id")] public string? Id { get; init; }

    /// <summary>Resource type.</summary>
    [JsonPropertyName("type")] public string? Type { get; init; }

    /// <summary>Resource attributes.</summary>
    [JsonPropertyName("attributes")] public NetworkStatsChartAttributes? Attributes { get; init; }
}

/// <summary>Attributes of <see cref="NetworkStatsChart"/>.</summary>
public sealed class NetworkStatsChartAttributes
{
    /// <summary>Last recomputed time of the latest daily bucket.</summary>
    [JsonPropertyName("last_updated_at")] public DateTimeOffset? LastUpdatedAt { get; init; }

    /// <summary>Daily DEX stats, oldest first.</summary>
    [JsonPropertyName("buckets")] public IReadOnlyList<NetworkStatsBucket>? Buckets { get; init; }
}

/// <summary>DEX activity of a network in one time bucket.</summary>
public sealed class NetworkStatsBucket
{
    /// <summary>Start of the UTC day.</summary>
    [JsonPropertyName("timestamp")] public DateTimeOffset? Timestamp { get; init; }

    /// <summary>DEX volume in USD.</summary>
    [JsonPropertyName("volume_usd")] public decimal? VolumeUsd { get; init; }

    /// <summary>Number of swaps (buys and sells).</summary>
    [JsonPropertyName("tx_count")] public long? TxCount { get; init; }

    /// <summary>Number of unique wallets that swapped.</summary>
    [JsonPropertyName("unique_traders")] public long? UniqueTraders { get; init; }

    /// <summary>Number of DEXes with at least one swap.</summary>
    [JsonPropertyName("active_dexes_count")] public long? ActiveDexesCount { get; init; }
}
