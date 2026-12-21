using System.Text.Json.Serialization;

namespace CoinGecko.Api.Models.Onchain;

/// <summary>A liquidity add or remove on a pool.</summary>
public sealed class OnchainLiquidityEvent
{
    /// <summary>Resource id.</summary>
    [JsonPropertyName("id")] public string? Id { get; init; }

    /// <summary>Resource type.</summary>
    [JsonPropertyName("type")] public string? Type { get; init; }

    /// <summary>Resource attributes.</summary>
    [JsonPropertyName("attributes")] public OnchainLiquidityEventAttributes? Attributes { get; init; }
}

/// <summary>Attributes of <see cref="OnchainLiquidityEvent"/>.</summary>
public sealed class OnchainLiquidityEventAttributes
{
    /// <summary>Block number of the liquidity event.</summary>
    [JsonPropertyName("block_number")] public long? BlockNumber { get; init; }

    /// <summary>Transaction hash.</summary>
    [JsonPropertyName("tx_hash")] public string? TxHash { get; init; }

    /// <summary>Transaction sender address.</summary>
    [JsonPropertyName("tx_from_address")] public string? TxFromAddress { get; init; }

    /// <summary>Block timestamp.</summary>
    [JsonPropertyName("block_timestamp")] public DateTimeOffset? BlockTimestamp { get; init; }

    /// <summary>Liquidity event kind (add or remove). One of <c>add</c>, <c>remove</c>.</summary>
    [JsonPropertyName("kind")] public string? Kind { get; init; }

    /// <summary>Base token contract address.</summary>
    [JsonPropertyName("base_token_address")] public string? BaseTokenAddress { get; init; }

    /// <summary>Amount of base token added or removed.</summary>
    [JsonPropertyName("base_token_amount")] public decimal? BaseTokenAmount { get; init; }

    /// <summary>Quote token contract address.</summary>
    [JsonPropertyName("quote_token_address")] public string? QuoteTokenAddress { get; init; }

    /// <summary>Amount of quote token added or removed.</summary>
    [JsonPropertyName("quote_token_amount")] public decimal? QuoteTokenAmount { get; init; }

    /// <summary>Price of base token in USD at the time of the event.</summary>
    [JsonPropertyName("base_token_price_in_usd")] public decimal? BaseTokenPriceInUsd { get; init; }

    /// <summary>Price of quote token in USD at the time of the event.</summary>
    [JsonPropertyName("quote_token_price_in_usd")] public decimal? QuoteTokenPriceInUsd { get; init; }

    /// <summary>Total value of the liquidity event in USD.</summary>
    [JsonPropertyName("volume_in_usd")] public decimal? VolumeInUsd { get; init; }
}
