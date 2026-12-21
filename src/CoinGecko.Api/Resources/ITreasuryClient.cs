using CoinGecko.Api.Models;

namespace CoinGecko.Api.Resources;

/// <summary>Sub-client for CoinGecko's Public Treasury endpoints (companies and governments).</summary>
public interface ITreasuryClient
{
    /// <summary>Returns the id map of public companies and governments with crypto treasuries. <c>GET /entities/list</c></summary>
    Task<IReadOnlyList<TreasuryEntityListItem>> GetEntityListAsync(TreasuryEntityType? entityType = null, int? perPage = null, int? page = null, CancellationToken ct = default);

    /// <summary>Returns the companies or governments holding a coin. <c>GET /{companies|governments}/public_treasury/{coinId}</c></summary>
    Task<PublicTreasuryHoldings> GetHoldingsByCoinAsync(TreasuryEntityType entityType, string coinId, PublicTreasuryOptions? options = null, CancellationToken ct = default);

    /// <summary>Returns the treasury of one company or government. Change windows accept <c>7d</c>, <c>14d</c>, <c>30d</c>, <c>90d</c>, <c>1y</c> and <c>ytd</c>. <c>GET /public_treasury/{entityId}</c></summary>
    Task<TreasuryEntity> GetEntityAsync(string entityId, IReadOnlyList<string>? holdingAmountChange = null, IReadOnlyList<string>? holdingChangePercentage = null, CancellationToken ct = default);

    /// <summary>Returns the historical holdings of one coin by an entity. <c>days</c> is <c>7</c>, <c>14</c>, <c>30</c>, <c>90</c>, <c>180</c>, <c>365</c>, <c>730</c> or <c>max</c>. <c>GET /public_treasury/{entityId}/{coinId}/holding_chart</c></summary>
    Task<TreasuryHoldingChart> GetHoldingChartAsync(string entityId, string coinId, string days, bool includeEmptyIntervals = false, CancellationToken ct = default);

    /// <summary>Returns the buys and sells of an entity. <c>GET /public_treasury/{entityId}/transaction_history</c></summary>
    Task<IReadOnlyList<TreasuryTransaction>> GetTransactionsAsync(string entityId, TreasuryTransactionsOptions? options = null, CancellationToken ct = default);

    /// <summary>Auto-paginates <see cref="GetTransactionsAsync"/>; <c>Page</c> is managed automatically.</summary>
    IAsyncEnumerable<TreasuryTransaction> EnumerateTransactionsAsync(string entityId, TreasuryTransactionsOptions? options = null, CancellationToken ct = default);
}
