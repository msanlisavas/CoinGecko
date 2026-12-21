using System.Text.Json.Serialization;

namespace CoinGecko.Api.WebSockets.Ticks;

/// <summary>G1 channel tick — GeckoTerminal onchain token price.</summary>
public sealed class OnchainTokenPriceTick
{
    /// <summary>Channel code (always <c>"G1"</c>).</summary>
    [JsonPropertyName("c")] public string? ChannelCode { get; init; }
    /// <summary>Network id.</summary>
    [JsonPropertyName("n")] public string? NetworkId { get; init; }
    /// <summary>Token contract address.</summary>
    [JsonPropertyName("ta")] public string? TokenAddress { get; init; }
    /// <summary>Price in USD.</summary>
    [JsonPropertyName("p")] public decimal? PriceUsd { get; init; }
    /// <summary>24-hour percentage change of the USD price.</summary>
    [JsonPropertyName("pp")] public decimal? PricePercentChange24h { get; init; }
    /// <summary>Market cap in USD.</summary>
    [JsonPropertyName("m")] public decimal? MarketCapUsd { get; init; }
    /// <summary>24-hour volume in USD.</summary>
    [JsonPropertyName("v")] public decimal? Volume24hUsd { get; init; }
    /// <summary>Reserve in USD of the token's most liquid pool.</summary>
    [JsonPropertyName("r")] public decimal? ReserveUsd { get; init; }
    /// <summary>Total reserve in USD across all of the token's pools.</summary>
    [JsonPropertyName("tr")] public decimal? TotalReserveUsd { get; init; }
    /// <summary>Address of the token's most liquid pool.</summary>
    [JsonPropertyName("pa")] public string? PoolAddress { get; init; }
    /// <summary>UTC timestamp.</summary>
    public DateTimeOffset Timestamp { get; init; }

    /// <summary>Raw unix-seconds float.</summary>
    [JsonPropertyName("t")]
    [JsonInclude]
    internal double RawT
    {
        get => Timestamp.ToUnixTimeMilliseconds() / 1000.0;
        init => Timestamp = DateTimeOffset.FromUnixTimeMilliseconds((long)(value * 1000));
    }
}
