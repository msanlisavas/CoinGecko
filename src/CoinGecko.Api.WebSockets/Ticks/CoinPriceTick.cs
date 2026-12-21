using System.Text.Json.Serialization;

namespace CoinGecko.Api.WebSockets.Ticks;

/// <summary>C1 channel tick — CoinGecko.com aggregated coin price.</summary>
public sealed class CoinPriceTick
{
    /// <summary>Channel code (always <c>"C1"</c>).</summary>
    [JsonPropertyName("c")] public string? ChannelCode { get; init; }
    /// <summary>Coin id.</summary>
    [JsonPropertyName("i")] public string? CoinId { get; init; }
    /// <summary>Quote currency code.</summary>
    [JsonPropertyName("vs")] public string? VsCurrency { get; init; }
    /// <summary>Current price in quote currency; <c>null</c> when unavailable.</summary>
    [JsonPropertyName("p")] public decimal? Price { get; init; }
    /// <summary>24-hour percentage change.</summary>
    [JsonPropertyName("pp")] public decimal? PricePercentChange24h { get; init; }
    /// <summary>7-day percentage change.</summary>
    [JsonPropertyName("pp7d")] public decimal? PricePercentChange7d { get; init; }
    /// <summary>30-day percentage change.</summary>
    [JsonPropertyName("pp30d")] public decimal? PricePercentChange30d { get; init; }
    /// <summary>60-day percentage change.</summary>
    [JsonPropertyName("pp60d")] public decimal? PricePercentChange60d { get; init; }
    /// <summary>1-year percentage change.</summary>
    [JsonPropertyName("pp1y")] public decimal? PricePercentChange1y { get; init; }
    /// <summary>Circulating supply.</summary>
    [JsonPropertyName("cs")] public decimal? CirculatingSupply { get; init; }
    /// <summary>Fully diluted valuation in the quote currency.</summary>
    [JsonPropertyName("fdv")] public decimal? FullyDilutedValuation { get; init; }
    /// <summary>Market cap.</summary>
    [JsonPropertyName("m")] public decimal? MarketCap { get; init; }
    /// <summary>24h volume.</summary>
    [JsonPropertyName("v")] public decimal? Volume24h { get; init; }
    /// <summary>UTC timestamp (parsed from unix seconds, possibly fractional).</summary>
    public DateTimeOffset Timestamp { get; init; }

    /// <summary>Raw <c>t</c> field (unix seconds as float, assigned by deserializer, translated to <see cref="Timestamp"/> on construction).</summary>
    [JsonPropertyName("t")]
    [JsonInclude]
    internal double RawT
    {
        get => Timestamp.ToUnixTimeMilliseconds() / 1000.0;
        init => Timestamp = DateTimeOffset.FromUnixTimeMilliseconds((long)(value * 1000));
    }
}
