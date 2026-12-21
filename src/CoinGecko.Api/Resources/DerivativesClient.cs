using System.Net.Http.Json;
using CoinGecko.Api.Internal;
using CoinGecko.Api.Models;
using CoinGecko.Api.Serialization;

namespace CoinGecko.Api.Resources;

internal sealed class DerivativesClient(HttpClient http) : IDerivativesClient
{
    private readonly HttpClient _http = http;

    public async Task<IReadOnlyList<Derivative>> GetTickersAsync(
        DerivativeTickersOptions? options = null, CancellationToken ct = default)
    {
        var qs = new QueryStringBuilder()
            .AddList("coin_ids", options?.CoinIds)
            .AddList("rwa_ids", options?.RwaIds)
            .AddList("exchange_ids", options?.ExchangeIds)
            .Add("contract_type", options?.ContractType)
            .Add("order", options?.Order)
            .Add("per_page", options?.PerPage)
            .Add("page", options?.Page);
        using var req = new HttpRequestMessage(HttpMethod.Get, "derivatives" + qs);
        using var resp = await _http.SendAsync(req, HttpCompletionOption.ResponseHeadersRead, ct).ConfigureAwait(false);
        resp.EnsureSuccessStatusCode();
        return await resp.Content.ReadFromJsonAsync(CoinGeckoJsonContext.Default.DerivativeArray, ct).ConfigureAwait(false)
            ?? throw new InvalidOperationException("CoinGecko returned empty body for /derivatives.");
    }

    public async Task<IReadOnlyList<DerivativeExchange>> GetExchangesAsync(
        DerivativeExchangesOptions? options = null, CancellationToken ct = default)
    {
        var qs = new QueryStringBuilder()
            .Add("order", options?.Order)
            .Add("per_page", options?.PerPage)
            .Add("page", options?.Page);
        using var req = new HttpRequestMessage(HttpMethod.Get, "derivatives/exchanges" + qs.ToString());
        using var resp = await _http.SendAsync(req, HttpCompletionOption.ResponseHeadersRead, ct).ConfigureAwait(false);
        resp.EnsureSuccessStatusCode();
        return await resp.Content.ReadFromJsonAsync(CoinGeckoJsonContext.Default.DerivativeExchangeArray, ct).ConfigureAwait(false)
            ?? throw new InvalidOperationException("CoinGecko returned empty body for /derivatives/exchanges.");
    }

    public async Task<DerivativeExchangeDetail> GetExchangeAsync(
        string id, bool includeTickers = false, bool unexpiredTickersOnly = false, CancellationToken ct = default)
    {
        var path = UriTemplateExpander.Expand("derivatives/exchanges/{id}", new[] { ("id", id) });
        var qs = new QueryStringBuilder()
            .Add("include_tickers", unexpiredTickersOnly ? "unexpired" : includeTickers ? "all" : null);
        using var req = new HttpRequestMessage(HttpMethod.Get, path + qs.ToString());
        using var resp = await _http.SendAsync(req, HttpCompletionOption.ResponseHeadersRead, ct).ConfigureAwait(false);
        resp.EnsureSuccessStatusCode();
        return await resp.Content.ReadFromJsonAsync(CoinGeckoJsonContext.Default.DerivativeExchangeDetail, ct).ConfigureAwait(false)
            ?? throw new InvalidOperationException($"CoinGecko returned empty body for /derivatives/exchanges/{id}.");
    }

    public async Task<IReadOnlyList<DerivativeExchangeListItem>> GetExchangeListAsync(CancellationToken ct = default)
    {
        using var req = new HttpRequestMessage(HttpMethod.Get, "derivatives/exchanges/list");
        using var resp = await _http.SendAsync(req, HttpCompletionOption.ResponseHeadersRead, ct).ConfigureAwait(false);
        resp.EnsureSuccessStatusCode();
        return await resp.Content.ReadFromJsonAsync(CoinGeckoJsonContext.Default.DerivativeExchangeListItemArray, ct).ConfigureAwait(false)
            ?? throw new InvalidOperationException("CoinGecko returned empty body for /derivatives/exchanges/list.");
    }

    public IAsyncEnumerable<DerivativeExchange> EnumerateExchangesAsync(
        DerivativeExchangesOptions? options = null, CancellationToken ct = default)
    {
        var baseOptions = options ?? new DerivativeExchangesOptions();
        return PaginationHelper.EnumerateAsync<DerivativeExchange>(
            fetchPage: async (page, c) =>
                await GetExchangesAsync(baseOptions with { Page = page }, c).ConfigureAwait(false),
            perPage: baseOptions.PerPage,
            ct: ct);
    }

    public async Task<IReadOnlyList<DerivativeUnderlyingListItem>> GetUnderlyingListAsync(string? underlyingType = null, CancellationToken ct = default)
    {
        var qs = new QueryStringBuilder()
            .Add("underlying_type", underlyingType);
        return await _http.GetJsonAsync("derivatives/underlyings/list" + qs, CoinGeckoJsonContext.Default.DerivativeUnderlyingListItemArray, ct).ConfigureAwait(false);
    }

    public async Task<IReadOnlyList<DerivativeUnderlying>> GetUnderlyingsAsync(DerivativeUnderlyingsOptions? options = null, CancellationToken ct = default)
    {
        var qs = new QueryStringBuilder()
            .AddList("coin_ids", options?.CoinIds)
            .AddList("rwa_ids", options?.RwaIds)
            .Add("underlying_type", options?.UnderlyingType)
            .Add("order", options?.Order)
            .Add("per_page", options?.PerPage)
            .Add("page", options?.Page);
        return await _http.GetJsonAsync("derivatives/underlyings" + qs, CoinGeckoJsonContext.Default.DerivativeUnderlyingArray, ct, CoinGeckoPlan.Analyst).ConfigureAwait(false);
    }

    public Task<LiquidationHeatmap> GetLiquidationHeatmapAsync(string exchangeId, string coinId, string? model = null, string? duration = null, CancellationToken ct = default)
    {
        var qs = new QueryStringBuilder()
            .Add("exchange_id", exchangeId)
            .Add("coin_id", coinId)
            .Add("model", model)
            .Add("duration", duration);
        return _http.GetJsonAsync("derivatives/liquidation_heatmap" + qs, CoinGeckoJsonContext.Default.LiquidationHeatmap, ct, CoinGeckoPlan.Analyst);
    }

    public Task<LiquidationMap> GetLiquidationMapAsync(string exchangeId, string coinId, string? model = null, string? duration = null, CancellationToken ct = default)
    {
        var qs = new QueryStringBuilder()
            .Add("exchange_id", exchangeId)
            .Add("coin_id", coinId)
            .Add("model", model)
            .Add("duration", duration);
        return _http.GetJsonAsync("derivatives/liquidation_map" + qs, CoinGeckoJsonContext.Default.LiquidationMap, ct, CoinGeckoPlan.Analyst);
    }

    public IAsyncEnumerable<Derivative> EnumerateTickersAsync(DerivativeTickersOptions? options = null, CancellationToken ct = default)
    {
        var baseOptions = options ?? new DerivativeTickersOptions();
        return PaginationHelper.EnumerateAsync(
            (page, c) => GetTickersAsync(baseOptions with { Page = page }, c), baseOptions.PerPage, ct);
    }
}
