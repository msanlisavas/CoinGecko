using System.Text.Json.Serialization;

namespace CoinGecko.Api.Models;

/// <summary>Wire shape of the supply-chart endpoints; only the series that was asked for is present.</summary>
internal sealed class SupplyChartEnvelope
{
    [JsonPropertyName("circulating_supply")] public SupplyPoint[]? CirculatingSupply { get; init; }
    [JsonPropertyName("total_supply")] public SupplyPoint[]? TotalSupply { get; init; }
}
