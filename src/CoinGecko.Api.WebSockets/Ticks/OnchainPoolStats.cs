using System.Text.Json.Serialization;

namespace CoinGecko.Api.WebSockets.Ticks;

/// <summary>G5 channel tick — rolling buy/sell statistics of a DEX pool.</summary>
public sealed class OnchainPoolStats
{
    /// <summary>Channel code (always <c>"G5"</c>).</summary>
    [JsonPropertyName("c")] public string? ChannelCode { get; init; }
    /// <summary>Network id.</summary>
    [JsonPropertyName("n")] public string? NetworkId { get; init; }
    /// <summary>Pool contract address.</summary>
    [JsonPropertyName("pa")] public string? PoolAddress { get; init; }
    /// <summary>Stats over the last 5 minutes.</summary>
    [JsonPropertyName("m5")] public OnchainPoolStatsWindow? M5 { get; init; }
    /// <summary>Stats over the last 15 minutes.</summary>
    [JsonPropertyName("m15")] public OnchainPoolStatsWindow? M15 { get; init; }
    /// <summary>Stats over the last 30 minutes.</summary>
    [JsonPropertyName("m30")] public OnchainPoolStatsWindow? M30 { get; init; }
    /// <summary>Stats over the last hour.</summary>
    [JsonPropertyName("h1")] public OnchainPoolStatsWindow? H1 { get; init; }
    /// <summary>Stats over the last 6 hours.</summary>
    [JsonPropertyName("h6")] public OnchainPoolStatsWindow? H6 { get; init; }
    /// <summary>Stats over the last 24 hours.</summary>
    [JsonPropertyName("h24")] public OnchainPoolStatsWindow? H24 { get; init; }
    /// <summary>UTC timestamp.</summary>
    public DateTimeOffset Timestamp { get; init; }

    /// <summary>Raw unix seconds.</summary>
    [JsonPropertyName("t")]
    [JsonInclude]
    internal long RawT
    {
        get => Timestamp.ToUnixTimeSeconds();
        init => Timestamp = DateTimeOffset.FromUnixTimeSeconds(value);
    }
}

/// <summary>Statistics for one rolling window.</summary>
public sealed class OnchainPoolStatsWindow
{
    /// <summary>Buy trades.</summary>
    [JsonPropertyName("b")] public long? Buys { get; init; }
    /// <summary>Sell trades.</summary>
    [JsonPropertyName("s")] public long? Sells { get; init; }
    /// <summary>Unique buyers.</summary>
    [JsonPropertyName("by")] public long? Buyers { get; init; }
    /// <summary>Unique sellers.</summary>
    [JsonPropertyName("sl")] public long? Sellers { get; init; }
    /// <summary>Buy volume in USD.</summary>
    [JsonPropertyName("bvo")] public decimal? BuyVolumeUsd { get; init; }
    /// <summary>Sell volume in USD.</summary>
    [JsonPropertyName("svo")] public decimal? SellVolumeUsd { get; init; }
}
