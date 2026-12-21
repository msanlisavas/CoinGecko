using System.Text.Json.Serialization;
using CoinGecko.Api.Serialization;

namespace CoinGecko.Api.Models;

/// <summary>A public company or government tracked for crypto treasury holdings.</summary>
public sealed class TreasuryEntityListItem
{
    /// <summary>Entity ID.</summary>
    [JsonPropertyName("id")] public string? Id { get; init; }

    /// <summary>Ticker symbol of public company.</summary>
    [JsonPropertyName("symbol")] public string? Symbol { get; init; }

    /// <summary>Entity name.</summary>
    [JsonPropertyName("name")] public string? Name { get; init; }

    /// <summary>Country code.</summary>
    [JsonPropertyName("country")] public string? Country { get; init; }

    /// <summary>Financial Instrument Global Identifier (FIGI) of the entity.</summary>
    [JsonPropertyName("figi")] public string? Figi { get; init; }
}

/// <summary>Crypto treasury detail for one public company or government.</summary>
public sealed class TreasuryEntity
{
    /// <summary>Entity name.</summary>
    [JsonPropertyName("name")] public string? Name { get; init; }

    /// <summary>Entity ID.</summary>
    [JsonPropertyName("id")] public string? Id { get; init; }

    /// <summary>Entity type: company or government.</summary>
    [JsonPropertyName("type")] public string? Type { get; init; }

    /// <summary>Stock market ticker symbol.</summary>
    [JsonPropertyName("symbol")] public string? Symbol { get; init; }

    /// <summary>Country code.</summary>
    [JsonPropertyName("country")] public string? Country { get; init; }

    /// <summary>Financial Instrument Global Identifier (FIGI) of the entity.</summary>
    [JsonPropertyName("figi")] public string? Figi { get; init; }

    /// <summary>Official website URL.</summary>
    [JsonPropertyName("website_url")] public string? WebsiteUrl { get; init; }

    /// <summary>Official Twitter handle.</summary>
    [JsonPropertyName("twitter_screen_name")] public string? TwitterScreenName { get; init; }

    /// <summary>Total current value of all holdings in USD.</summary>
    [JsonPropertyName("total_treasury_value_usd")] public decimal? TotalTreasuryValueUsd { get; init; }

    /// <summary>Unrealized profit and loss (current value minus total entry value).</summary>
    [JsonPropertyName("unrealized_pnl")] public decimal? UnrealizedPnl { get; init; }

    /// <summary>Market to net asset value ratio.</summary>
    [JsonPropertyName("m_nav")] public decimal? MNav { get; init; }

    /// <summary>Total asset value per share in USD.</summary>
    [JsonPropertyName("total_asset_value_per_share_usd")] public decimal? TotalAssetValuePerShareUsd { get; init; }

    /// <summary>List of cryptocurrency assets held by the entity.</summary>
    [JsonPropertyName("holdings")] public IReadOnlyList<TreasuryHolding>? Holdings { get; init; }
}

/// <summary>One coin held by a treasury entity.</summary>
public sealed class TreasuryHolding
{
    /// <summary>Coin ID.</summary>
    [JsonPropertyName("coin_id")] public string? CoinId { get; init; }

    /// <summary>Amount of cryptocurrency held.</summary>
    [JsonPropertyName("amount")] public decimal? Amount { get; init; }

    /// <summary>Percentage of total crypto supply.</summary>
    [JsonPropertyName("percentage_of_total_supply")] public decimal? PercentageOfTotalSupply { get; init; }

    /// <summary>Amount of cryptocurrency per share.</summary>
    [JsonPropertyName("amount_per_share")] public decimal? AmountPerShare { get; init; }

    /// <summary>Percentage of entity's total treasury value.</summary>
    [JsonPropertyName("entity_value_usd_percentage")] public decimal? EntityValueUsdPercentage { get; init; }

    /// <summary>Current value of holdings in USD.</summary>
    [JsonPropertyName("current_value_usd")] public decimal? CurrentValueUsd { get; init; }

    /// <summary>Total entry cost in USD.</summary>
    [JsonPropertyName("total_entry_value_usd")] public decimal? TotalEntryValueUsd { get; init; }

    /// <summary>Average entry cost per unit in USD.</summary>
    [JsonPropertyName("average_entry_value_usd")] public decimal? AverageEntryValueUsd { get; init; }

    /// <summary>Unrealized profit and loss for this holding.</summary>
    [JsonPropertyName("unrealized_pnl")] public decimal? UnrealizedPnl { get; init; }

    /// <summary>Holding amount changes over different timeframes.</summary>
    [JsonPropertyName("holding_amount_change")] public IReadOnlyDictionary<string, decimal?>? HoldingAmountChange { get; init; }

    /// <summary>Holding change percentages over different timeframes.</summary>
    [JsonPropertyName("holding_change_percentage")] public IReadOnlyDictionary<string, decimal?>? HoldingChangePercentage { get; init; }
}

/// <summary>Historical holdings of one coin by a treasury entity.</summary>
public sealed class TreasuryHoldingChart
{
    /// <summary>Historical holdings data as [timestamp, amount] pairs.</summary>
    [JsonPropertyName("holdings")] public IReadOnlyList<TimestampedValue>? Holdings { get; init; }

    /// <summary>Historical holdings value in USD as [timestamp, value_usd] pairs.</summary>
    [JsonPropertyName("holding_value_in_usd")] public IReadOnlyList<TimestampedValue>? HoldingValueInUsd { get; init; }
}

/// <summary>Transaction history envelope for a treasury entity.</summary>
internal sealed class TreasuryTransactions
{
    /// <summary>Transactions.</summary>
    [JsonPropertyName("transactions")] public IReadOnlyList<TreasuryTransaction>? Transactions { get; init; }
}

/// <summary>A single treasury buy or sell.</summary>
public sealed class TreasuryTransaction
{
    /// <summary>Transaction date in UNIX timestamp.</summary>
    [JsonConverter(typeof(UnixMillisecondsConverter))]
    [JsonPropertyName("date")] public DateTimeOffset? Date { get; init; }

    /// <summary>Source document URL.</summary>
    [JsonPropertyName("source_url")] public string? SourceUrl { get; init; }

    /// <summary>Coin ID.</summary>
    [JsonPropertyName("coin_id")] public string? CoinId { get; init; }

    /// <summary>Transaction type. One of <c>buy</c>, <c>sell</c>.</summary>
    [JsonPropertyName("type")] public string? Type { get; init; }

    /// <summary>Net change in holdings after the transaction.</summary>
    [JsonPropertyName("holding_net_change")] public decimal? HoldingNetChange { get; init; }

    /// <summary>Transaction value in USD.</summary>
    [JsonPropertyName("transaction_value_usd")] public decimal? TransactionValueUsd { get; init; }

    /// <summary>Total holding balance after the transaction.</summary>
    [JsonPropertyName("holding_balance")] public decimal? HoldingBalance { get; init; }

    /// <summary>Average entry value in USD after the transaction.</summary>
    [JsonPropertyName("average_entry_value_usd")] public decimal? AverageEntryValueUsd { get; init; }
}

/// <summary>Aggregated public treasury holdings of a coin, for either companies or governments.</summary>
public sealed class PublicTreasuryHoldings
{
    /// <summary>Total holdings across all entities, in coin units.</summary>
    [JsonPropertyName("total_holdings")] public decimal? TotalHoldings { get; init; }

    /// <summary>Total value of the holdings in USD.</summary>
    [JsonPropertyName("total_value_usd")] public decimal? TotalValueUsd { get; init; }

    /// <summary>Share of the coin's market cap held by these entities.</summary>
    [JsonPropertyName("market_cap_dominance")] public decimal? MarketCapDominance { get; init; }

    /// <summary>Company rows; <c>null</c> when governments were requested.</summary>
    [JsonPropertyName("companies")] public IReadOnlyList<Company>? Companies { get; init; }

    /// <summary>Government rows; <c>null</c> when companies were requested.</summary>
    [JsonPropertyName("governments")] public IReadOnlyList<Company>? Governments { get; init; }

    /// <summary>Whichever of <see cref="Companies"/> or <see cref="Governments"/> was returned.</summary>
    [JsonIgnore] public IReadOnlyList<Company> Entities => Companies ?? Governments ?? [];
}

/// <summary>Kind of public treasury entity.</summary>
public enum TreasuryEntityType
{
    /// <summary>Public companies.</summary>
    Company = 0,

    /// <summary>Governments.</summary>
    Government,
}

/// <summary>Query options for treasury holdings by coin.</summary>
public sealed record PublicTreasuryOptions
{
    /// <summary>Results per page (1–250). Upstream default: 250.</summary>
    public int? PerPage { get; init; }

    /// <summary>Page number (1-based).</summary>
    public int Page { get; init; } = 1;

    /// <summary><c>total_holdings_usd_desc</c> (default) or <c>total_holdings_usd_asc</c>.</summary>
    public string? Order { get; init; }
}

/// <summary>Query options for the treasury transaction history of an entity.</summary>
public sealed record TreasuryTransactionsOptions
{
    /// <summary>Only return transactions in these coins.</summary>
    public IReadOnlyList<string>? CoinIds { get; init; }

    /// <summary>Sort order, e.g. <c>date_desc</c> (default) or <c>transaction_value_usd_desc</c>.</summary>
    public string? Order { get; init; }

    /// <summary>Results per page (1–250).</summary>
    public int PerPage { get; init; } = 100;

    /// <summary>Page number (1-based). Pages after the first require Analyst or above.</summary>
    public int Page { get; init; } = 1;
}
