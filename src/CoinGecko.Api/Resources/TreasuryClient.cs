using CoinGecko.Api.Internal;
using CoinGecko.Api.Models;
using CoinGecko.Api.Serialization;

namespace CoinGecko.Api.Resources;

internal sealed class TreasuryClient(HttpClient http) : ITreasuryClient
{
    private readonly HttpClient _http = http;

    public async Task<IReadOnlyList<TreasuryEntityListItem>> GetEntityListAsync(TreasuryEntityType? entityType = null, int? perPage = null, int? page = null, CancellationToken ct = default)
    {
        var qs = new QueryStringBuilder()
            .Add("entity_type", entityType is { } type ? (type == TreasuryEntityType.Government ? "government" : "company") : null)
            .Add("per_page", perPage)
            .Add("page", page);
        return await _http.GetJsonAsync("entities/list" + qs, CoinGeckoJsonContext.Default.TreasuryEntityListItemArray, ct).ConfigureAwait(false);
    }

    public Task<PublicTreasuryHoldings> GetHoldingsByCoinAsync(TreasuryEntityType entityType, string coinId, PublicTreasuryOptions? options = null, CancellationToken ct = default)
    {
        var entity = entityType == TreasuryEntityType.Government ? "governments" : "companies";
        var path = UriTemplateExpander.Expand("{entity}/public_treasury/{coinId}", [("entity", entity), ("coinId", coinId)]);
        var qs = new QueryStringBuilder()
            .Add("per_page", options?.PerPage)
            .Add("page", options?.Page)
            .Add("order", options?.Order);
        return _http.GetJsonAsync(path + qs, CoinGeckoJsonContext.Default.PublicTreasuryHoldings, ct);
    }

    public Task<TreasuryEntity> GetEntityAsync(string entityId, IReadOnlyList<string>? holdingAmountChange = null, IReadOnlyList<string>? holdingChangePercentage = null, CancellationToken ct = default)
    {
        var path = UriTemplateExpander.Expand("public_treasury/{entityId}", [("entityId", entityId)]);
        var qs = new QueryStringBuilder()
            .AddList("holding_amount_change", holdingAmountChange)
            .AddList("holding_change_percentage", holdingChangePercentage);
        return _http.GetJsonAsync(path + qs, CoinGeckoJsonContext.Default.TreasuryEntity, ct);
    }

    public Task<TreasuryHoldingChart> GetHoldingChartAsync(string entityId, string coinId, string days, bool includeEmptyIntervals = false, CancellationToken ct = default)
    {
        var path = UriTemplateExpander.Expand("public_treasury/{entityId}/{coinId}/holding_chart", [("entityId", entityId), ("coinId", coinId)]);
        var qs = new QueryStringBuilder()
            .Add("days", days)
            .AddFlag("include_empty_intervals", includeEmptyIntervals);
        return _http.GetJsonAsync(path + qs, CoinGeckoJsonContext.Default.TreasuryHoldingChart, ct);
    }

    public async Task<IReadOnlyList<TreasuryTransaction>> GetTransactionsAsync(string entityId, TreasuryTransactionsOptions? options = null, CancellationToken ct = default)
    {
        var path = UriTemplateExpander.Expand("public_treasury/{entityId}/transaction_history", [("entityId", entityId)]);
        var qs = new QueryStringBuilder()
            .AddList("coin_ids", options?.CoinIds)
            .Add("order", options?.Order)
            .Add("per_page", options?.PerPage)
            .Add("page", options?.Page);
        var envelope = await _http.GetJsonAsync(path + qs, CoinGeckoJsonContext.Default.TreasuryTransactions, ct).ConfigureAwait(false);
        return envelope.Transactions ?? [];
    }

    public IAsyncEnumerable<TreasuryTransaction> EnumerateTransactionsAsync(string entityId, TreasuryTransactionsOptions? options = null, CancellationToken ct = default)
    {
        var baseOptions = options ?? new TreasuryTransactionsOptions();
        return PaginationHelper.EnumerateAsync(
            (page, c) => GetTransactionsAsync(entityId, baseOptions with { Page = page }, c), baseOptions.PerPage, ct);
    }
}
