using System.Text.Json.Serialization;

namespace CoinGecko.Api.Models;

/// <summary>BTC-to-currency exchange rates from <c>/exchange_rates</c>.</summary>
public sealed class ExchangeRates
{
    /// <summary>Rates keyed by currency code (e.g. <c>usd</c>, <c>eth</c>).</summary>
    [JsonPropertyName("rates")] public IReadOnlyDictionary<string, ExchangeRate> Rates { get; init; } = new Dictionary<string, ExchangeRate>();
}

/// <summary>The value of one BTC in another currency.</summary>
public sealed class ExchangeRate
{
    /// <summary>Currency name.</summary>
    [JsonPropertyName("name")] public string? Name { get; init; }

    /// <summary>Currency unit or symbol.</summary>
    [JsonPropertyName("unit")] public string? Unit { get; init; }

    /// <summary>Units of this currency per 1 BTC.</summary>
    [JsonPropertyName("value")] public decimal? Value { get; init; }

    /// <summary><c>crypto</c>, <c>fiat</c> or <c>commodity</c>.</summary>
    [JsonPropertyName("type")] public string? Type { get; init; }
}
