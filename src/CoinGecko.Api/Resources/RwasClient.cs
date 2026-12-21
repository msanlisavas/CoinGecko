using CoinGecko.Api.Internal;
using CoinGecko.Api.Models;
using CoinGecko.Api.Serialization;

namespace CoinGecko.Api.Resources;

internal sealed class RwasClient(HttpClient http) : IRwasClient
{
    private readonly HttpClient _http = http;

    public async Task<IReadOnlyList<RwaListItem>> GetListAsync(string? assetType = null, CancellationToken ct = default)
    {
        var qs = new QueryStringBuilder()
            .Add("asset_type", assetType);
        return await _http.GetJsonAsync("rwas/list" + qs, CoinGeckoJsonContext.Default.RwaListItemArray, ct).ConfigureAwait(false);
    }

    public async Task<IReadOnlyList<RwaMarket>> GetMarketsAsync(RwaMarketsOptions? options = null, CancellationToken ct = default)
    {
        var qs = new QueryStringBuilder()
            .Add("asset_type", options?.AssetType)
            .AddList("ids", options?.Ids)
            .AddList("names", options?.Names)
            .AddList("symbols", options?.Symbols)
            .Add("issuer", options?.Issuer)
            .AddFlag("include_non_tokenized", options?.IncludeNonTokenized)
            .AddEnum("order", options?.Order)
            .Add("per_page", options?.PerPage)
            .Add("page", options?.Page)
            .AddFlag("sparkline", options?.Sparkline)
            .AddEnumList("price_change_percentage", options?.PriceChangePercentage)
            .Add("precision", options?.Precision);
        return await _http.GetJsonAsync("rwas/markets" + qs, CoinGeckoJsonContext.Default.RwaMarketArray, ct).ConfigureAwait(false);
    }

    public Task<Rwa> GetAsync(string id, RwaDetailOptions? options = null, CancellationToken ct = default)
    {
        var path = UriTemplateExpander.Expand("rwas/{id}", [("id", id)]);
        var qs = new QueryStringBuilder()
            .AddFlag("sparkline", options?.Sparkline)
            .AddFlag("tokens", options?.Tokens)
            .AddFlag("tokenized_market_data", options?.TokenizedMarketData)
            .AddFlag("perps_market_data", options?.PerpsMarketData);
        return _http.GetJsonAsync(path + qs, CoinGeckoJsonContext.Default.Rwa, ct);
    }

    public Task<RwaTickers> GetTickersAsync(string id, RwaTickersOptions? options = null, CancellationToken ct = default)
    {
        var path = UriTemplateExpander.Expand("rwas/{id}/tickers", [("id", id)]);
        var qs = new QueryStringBuilder()
            .AddList("issuer_ids", options?.IssuerIds)
            .AddList("exchange_ids", options?.ExchangeIds)
            .Add("page", options?.Page)
            .Add("order", options?.Order)
            .AddFlag("depth", options?.Depth)
            .Add("dex_pair_format", options?.DexPairFormat);
        return _http.GetJsonAsync(path + qs, CoinGeckoJsonContext.Default.RwaTickers, ct, CoinGeckoPlan.Basic);
    }

    public Task<RwaMarketChart> GetMarketChartAsync(string id, MarketChartRange days, string? interval = null, string? precision = null, CancellationToken ct = default)
    {
        var path = UriTemplateExpander.Expand("rwas/{id}/market_chart", [("id", id)]);
        var qs = new QueryStringBuilder()
            .AddEnum("days", days)
            .Add("interval", interval)
            .Add("precision", precision);
        return _http.GetJsonAsync(path + qs, CoinGeckoJsonContext.Default.RwaMarketChart, ct, CoinGeckoPlan.Basic);
    }

    public async Task<IReadOnlyList<RwaIssuerListItem>> GetIssuerListAsync(CancellationToken ct = default)
    {
        return await _http.GetJsonAsync("rwas/issuers/list", CoinGeckoJsonContext.Default.RwaIssuerListItemArray, ct).ConfigureAwait(false);
    }

    public Task<RwaIssuer> GetIssuerAsync(string id, CancellationToken ct = default)
    {
        var path = UriTemplateExpander.Expand("rwas/issuers/{id}", [("id", id)]);
        return _http.GetJsonAsync(path, CoinGeckoJsonContext.Default.RwaIssuer, ct);
    }

    public IAsyncEnumerable<RwaMarket> EnumerateMarketsAsync(RwaMarketsOptions? options = null, CancellationToken ct = default)
    {
        var baseOptions = options ?? new RwaMarketsOptions();
        return PaginationHelper.EnumerateAsync(
            (page, c) => GetMarketsAsync(baseOptions with { Page = page }, c), baseOptions.PerPage, ct);
    }
}
