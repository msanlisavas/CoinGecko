using System.Text.Json.Serialization;

namespace CoinGecko.Api.Models.Onchain;

/// <summary>Token balances of a wallet.</summary>
public sealed class WalletBalances
{
    /// <summary>Resource id.</summary>
    [JsonPropertyName("id")] public string? Id { get; init; }

    /// <summary>Resource type.</summary>
    [JsonPropertyName("type")] public string? Type { get; init; }

    /// <summary>Resource attributes.</summary>
    [JsonPropertyName("attributes")] public WalletBalancesAttributes? Attributes { get; init; }
}

/// <summary>Attributes of <see cref="WalletBalances"/>.</summary>
public sealed class WalletBalancesAttributes
{
    /// <summary>Wallet address queried.</summary>
    [JsonPropertyName("wallet_address")] public string? WalletAddress { get; init; }

    /// <summary>Total value of matching holdings in USD, across the requested networks only.</summary>
    [JsonPropertyName("total_value_usd")] public decimal? TotalValueUsd { get; init; }

    /// <summary>Number of matching holdings across the requested networks only.</summary>
    [JsonPropertyName("total_holdings")] public long? TotalHoldings { get; init; }

    /// <summary>Value and holding count per network, listing only networks holding a matching balance.</summary>
    [JsonPropertyName("networks")] public IReadOnlyList<WalletNetworkBalance>? Networks { get; init; }

    /// <summary>Token holdings, one entry per token.</summary>
    [JsonPropertyName("balances")] public IReadOnlyList<WalletTokenBalance>? Balances { get; init; }
}

/// <summary>Wallet totals on one network.</summary>
public sealed class WalletNetworkBalance
{
    /// <summary>Network ID.</summary>
    [JsonPropertyName("network")] public string? Network { get; init; }

    /// <summary>Total value of matching holdings on this network in USD.</summary>
    [JsonPropertyName("value_usd")] public decimal? ValueUsd { get; init; }

    /// <summary>Number of matching holdings on this network.</summary>
    [JsonPropertyName("holdings")] public long? Holdings { get; init; }

    /// <summary>Last updated timestamp.</summary>
    [JsonPropertyName("last_updated_at")] public DateTimeOffset? LastUpdatedAt { get; init; }
}

/// <summary>One token held by a wallet.</summary>
public sealed class WalletTokenBalance
{
    /// <summary>Network ID.</summary>
    [JsonPropertyName("network")] public string? Network { get; init; }

    /// <summary>Token contract address.</summary>
    [JsonPropertyName("address")] public string? Address { get; init; }

    /// <summary>Token type, such as native, erc20 or spl.</summary>
    [JsonPropertyName("token_type")] public string? TokenType { get; init; }

    /// <summary>Token name.</summary>
    [JsonPropertyName("name")] public string? Name { get; init; }

    /// <summary>Token symbol.</summary>
    [JsonPropertyName("symbol")] public string? Symbol { get; init; }

    /// <summary>Token decimals.</summary>
    [JsonPropertyName("decimals")] public int? Decimals { get; init; }

    /// <summary>CoinGecko coin ID.</summary>
    [JsonPropertyName("coingecko_coin_id")] public string? CoingeckoCoinId { get; init; }

    /// <summary>Token balance in the smallest unit, before decimals are applied.</summary>
    [JsonPropertyName("balance_raw")] public string? BalanceRaw { get; init; }

    /// <summary>Token balance at full precision.</summary>
    [JsonPropertyName("balance")] public decimal? Balance { get; init; }

    /// <summary>Token price in USD.</summary>
    [JsonPropertyName("price_usd")] public decimal? PriceUsd { get; init; }

    /// <summary>Value of the holding in USD.</summary>
    [JsonPropertyName("value_usd")] public decimal? ValueUsd { get; init; }

    /// <summary>24hr price change percentage.</summary>
    [JsonPropertyName("h24_price_change_percentage")] public decimal? H24PriceChangePercentage { get; init; }

    /// <summary>Total reserve in USD across all pools of the token.</summary>
    [JsonPropertyName("total_reserve_in_usd")] public decimal? TotalReserveInUsd { get; init; }
}

/// <summary>Realized and unrealized PnL of a wallet.</summary>
public sealed class WalletPnl
{
    /// <summary>Resource id.</summary>
    [JsonPropertyName("id")] public string? Id { get; init; }

    /// <summary>Resource type.</summary>
    [JsonPropertyName("type")] public string? Type { get; init; }

    /// <summary>Resource attributes.</summary>
    [JsonPropertyName("attributes")] public WalletPnlAttributes? Attributes { get; init; }
}

/// <summary>Attributes of <see cref="WalletPnl"/>.</summary>
public sealed class WalletPnlAttributes
{
    /// <summary>Wallet address queried.</summary>
    [JsonPropertyName("wallet_address")] public string? WalletAddress { get; init; }

    /// <summary>All-time realized PnL in USD, across the requested networks only.</summary>
    [JsonPropertyName("total_realized_pnl_usd")] public decimal? TotalRealizedPnlUsd { get; init; }

    /// <summary>All-time unrealized PnL in USD, across the requested networks only.</summary>
    [JsonPropertyName("total_unrealized_pnl_usd")] public decimal? TotalUnrealizedPnlUsd { get; init; }

    /// <summary>Number of tokens traded across the requested networks only.</summary>
    [JsonPropertyName("total_tokens")] public long? TotalTokens { get; init; }

    /// <summary>Realized PnL, unrealized PnL and token count per network, listing only networks where the wallet traded.</summary>
    [JsonPropertyName("networks")] public IReadOnlyList<WalletNetworkPnl>? Networks { get; init; }

    /// <summary>Trading stats and PnL, one entry per token.</summary>
    [JsonPropertyName("token_stats")] public IReadOnlyList<WalletTokenPnl>? TokenStats { get; init; }
}

/// <summary>Wallet PnL on one network.</summary>
public sealed class WalletNetworkPnl
{
    /// <summary>Network ID.</summary>
    [JsonPropertyName("network")] public string? Network { get; init; }

    /// <summary>Realized PnL on this network in USD.</summary>
    [JsonPropertyName("realized_pnl_usd")] public decimal? RealizedPnlUsd { get; init; }

    /// <summary>Unrealized PnL on this network in USD.</summary>
    [JsonPropertyName("unrealized_pnl_usd")] public decimal? UnrealizedPnlUsd { get; init; }

    /// <summary>Number of tokens traded on this network.</summary>
    [JsonPropertyName("tokens")] public long? Tokens { get; init; }
}

/// <summary>Wallet PnL for one token.</summary>
public sealed class WalletTokenPnl
{
    /// <summary>Network ID.</summary>
    [JsonPropertyName("network")] public string? Network { get; init; }

    /// <summary>Token contract address.</summary>
    [JsonPropertyName("address")] public string? Address { get; init; }

    /// <summary>Token name.</summary>
    [JsonPropertyName("name")] public string? Name { get; init; }

    /// <summary>Token symbol.</summary>
    [JsonPropertyName("symbol")] public string? Symbol { get; init; }

    /// <summary>Token decimals.</summary>
    [JsonPropertyName("decimals")] public int? Decimals { get; init; }

    /// <summary>Realized PnL in USD.</summary>
    [JsonPropertyName("realized_pnl_usd")] public decimal? RealizedPnlUsd { get; init; }

    /// <summary>Unrealized PnL in USD.</summary>
    [JsonPropertyName("unrealized_pnl_usd")] public decimal? UnrealizedPnlUsd { get; init; }

    /// <summary>Average buy price in USD.</summary>
    [JsonPropertyName("average_buy_price_usd")] public decimal? AverageBuyPriceUsd { get; init; }

    /// <summary>Average sell price in USD.</summary>
    [JsonPropertyName("average_sell_price_usd")] public decimal? AverageSellPriceUsd { get; init; }

    /// <summary>Total number of buy transactions.</summary>
    [JsonPropertyName("total_buy_count")] public long? TotalBuyCount { get; init; }

    /// <summary>Total number of sell transactions.</summary>
    [JsonPropertyName("total_sell_count")] public long? TotalSellCount { get; init; }

    /// <summary>Total buy token amount.</summary>
    [JsonPropertyName("total_buy_token_amount")] public decimal? TotalBuyTokenAmount { get; init; }

    /// <summary>Total sell token amount.</summary>
    [JsonPropertyName("total_sell_token_amount")] public decimal? TotalSellTokenAmount { get; init; }

    /// <summary>Total buy amount in USD.</summary>
    [JsonPropertyName("total_buy_usd")] public decimal? TotalBuyUsd { get; init; }

    /// <summary>Total sell amount in USD.</summary>
    [JsonPropertyName("total_sell_usd")] public decimal? TotalSellUsd { get; init; }
}

/// <summary>Daily realized PnL history of a wallet.</summary>
public sealed class WalletPnlChart
{
    /// <summary>Resource id.</summary>
    [JsonPropertyName("id")] public string? Id { get; init; }

    /// <summary>Resource type.</summary>
    [JsonPropertyName("type")] public string? Type { get; init; }

    /// <summary>Resource attributes.</summary>
    [JsonPropertyName("attributes")] public WalletPnlChartAttributes? Attributes { get; init; }
}

/// <summary>Attributes of <see cref="WalletPnlChart"/>.</summary>
public sealed class WalletPnlChartAttributes
{
    /// <summary>Wallet address queried.</summary>
    [JsonPropertyName("wallet_address")] public string? WalletAddress { get; init; }

    /// <summary>Last updated time, from the least recently updated requested network. Today's bucket includes trades up to this time.</summary>
    [JsonPropertyName("last_updated_at")] public DateTimeOffset? LastUpdatedAt { get; init; }

    /// <summary>Daily realized PnL and trading activity, oldest first.</summary>
    [JsonPropertyName("buckets")] public IReadOnlyList<WalletPnlBucket>? Buckets { get; init; }
}

/// <summary>One day of wallet PnL and trading activity.</summary>
public sealed class WalletPnlBucket
{
    /// <summary>Start of the UTC day.</summary>
    [JsonPropertyName("timestamp")] public DateTimeOffset? Timestamp { get; init; }

    /// <summary>Realized PnL in USD from sells on this day, across the requested networks.</summary>
    [JsonPropertyName("realized_pnl_usd")] public decimal? RealizedPnlUsd { get; init; }

    /// <summary>All-time realized PnL in USD up to and including this day, across the requested networks.</summary>
    [JsonPropertyName("cumulative_realized_pnl_usd")] public decimal? CumulativeRealizedPnlUsd { get; init; }

    /// <summary>Number of swaps (buys and sells) by the wallet on this day.</summary>
    [JsonPropertyName("trade_count")] public long? TradeCount { get; init; }

    /// <summary>Volume of those swaps in USD.</summary>
    [JsonPropertyName("volume_usd")] public decimal? VolumeUsd { get; init; }
}

/// <summary>A token transfer into or out of a wallet.</summary>
public sealed class WalletTransfer
{
    /// <summary>Resource id.</summary>
    [JsonPropertyName("id")] public string? Id { get; init; }

    /// <summary>Resource type.</summary>
    [JsonPropertyName("type")] public string? Type { get; init; }

    /// <summary>Resource attributes.</summary>
    [JsonPropertyName("attributes")] public WalletTransferAttributes? Attributes { get; init; }
}

/// <summary>Attributes of <see cref="WalletTransfer"/>.</summary>
public sealed class WalletTransferAttributes
{
    /// <summary>Block number of the transfer.</summary>
    [JsonPropertyName("block_number")] public long? BlockNumber { get; init; }

    /// <summary>Transaction hash.</summary>
    [JsonPropertyName("tx_hash")] public string? TxHash { get; init; }

    /// <summary>Transfer direction relative to the queried wallet, either in or out.</summary>
    [JsonPropertyName("direction")] public string? Direction { get; init; }

    /// <summary>Token contract address.</summary>
    [JsonPropertyName("token_address")] public string? TokenAddress { get; init; }

    /// <summary>Transfer amount in the smallest unit, before decimals are applied.</summary>
    [JsonPropertyName("amount_raw")] public string? AmountRaw { get; init; }

    /// <summary>Transfer amount at full precision.</summary>
    [JsonPropertyName("amount")] public decimal? Amount { get; init; }

    /// <summary>Block timestamp of the transfer.</summary>
    [JsonPropertyName("block_timestamp")] public DateTimeOffset? BlockTimestamp { get; init; }

    /// <summary>Sender address.</summary>
    [JsonPropertyName("from_address")] public string? FromAddress { get; init; }

    /// <summary>Recipient address.</summary>
    [JsonPropertyName("to_address")] public string? ToAddress { get; init; }

    /// <summary>Token name.</summary>
    [JsonPropertyName("name")] public string? Name { get; init; }

    /// <summary>Token symbol.</summary>
    [JsonPropertyName("symbol")] public string? Symbol { get; init; }

    /// <summary>Token decimals.</summary>
    [JsonPropertyName("decimals")] public int? Decimals { get; init; }
}
