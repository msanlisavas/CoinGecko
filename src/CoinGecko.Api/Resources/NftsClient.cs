using System.Net.Http.Json;
using System.Text.Json.Serialization;
using CoinGecko.Api.Internal;
using CoinGecko.Api.Models;
using CoinGecko.Api.Serialization;

namespace CoinGecko.Api.Resources;

internal sealed class NftsClient(HttpClient http) : INftsClient
{
    private readonly HttpClient _http = http;

    public async Task<IReadOnlyList<NftListItem>> GetListAsync(
        int perPage = 100, int page = 1, string? order = null, CancellationToken ct = default)
    {
        var qs = new QueryStringBuilder()
            .Add("order", order)
            .Add("per_page", perPage)
            .Add("page", page);
        using var req = new HttpRequestMessage(HttpMethod.Get, "nfts/list" + qs.ToString());
        using var resp = await _http.SendAsync(req, HttpCompletionOption.ResponseHeadersRead, ct).ConfigureAwait(false);
        resp.EnsureSuccessStatusCode();
        return await resp.Content.ReadFromJsonAsync(CoinGeckoJsonContext.Default.NftListItemArray, ct).ConfigureAwait(false)
            ?? throw new InvalidOperationException("CoinGecko returned empty body for /nfts/list.");
    }

    public async Task<Nft> GetAsync(string id, CancellationToken ct = default)
    {
        var path = UriTemplateExpander.Expand("nfts/{id}", new[] { ("id", id) });
        using var req = new HttpRequestMessage(HttpMethod.Get, path);
        using var resp = await _http.SendAsync(req, HttpCompletionOption.ResponseHeadersRead, ct).ConfigureAwait(false);
        resp.EnsureSuccessStatusCode();
        return await resp.Content.ReadFromJsonAsync(CoinGeckoJsonContext.Default.Nft, ct).ConfigureAwait(false)
            ?? throw new InvalidOperationException($"CoinGecko returned empty body for /nfts/{id}.");
    }

    public async Task<Nft> GetByContractAsync(
        string assetPlatformId, string contractAddress, CancellationToken ct = default)
    {
        var path = UriTemplateExpander.Expand(
            "nfts/{asset_platform_id}/contract/{contract_address}",
            new[] { ("asset_platform_id", assetPlatformId), ("contract_address", contractAddress) });
        using var req = new HttpRequestMessage(HttpMethod.Get, path);
        using var resp = await _http.SendAsync(req, HttpCompletionOption.ResponseHeadersRead, ct).ConfigureAwait(false);
        resp.EnsureSuccessStatusCode();
        return await resp.Content.ReadFromJsonAsync(CoinGeckoJsonContext.Default.Nft, ct).ConfigureAwait(false)
            ?? throw new InvalidOperationException($"CoinGecko returned empty body for /nfts/{assetPlatformId}/contract/{contractAddress}.");
    }

    public async Task<IReadOnlyList<NftMarket>> GetMarketsAsync(
        NftMarketsOptions? options = null, CancellationToken ct = default)
    {
        var qs = new QueryStringBuilder()
            .Add("asset_platform_id", options?.AssetPlatformId)
            .Add("order", options?.Order)
            .Add("per_page", options?.PerPage)
            .Add("page", options?.Page);
        using var req = new HttpRequestMessage(HttpMethod.Get, "nfts/markets" + qs.ToString());
        req.Options.Set(CoinGeckoRequestOptions.RequiredPlan, CoinGeckoPlan.Analyst);
        using var resp = await _http.SendAsync(req, HttpCompletionOption.ResponseHeadersRead, ct).ConfigureAwait(false);
        resp.EnsureSuccessStatusCode();
        return await resp.Content.ReadFromJsonAsync(CoinGeckoJsonContext.Default.NftMarketArray, ct).ConfigureAwait(false)
            ?? throw new InvalidOperationException("CoinGecko returned empty body for /nfts/markets.");
    }

    public async Task<IReadOnlyList<NftMarketChartPoint>> GetMarketChartAsync(
        string id, int days, CancellationToken ct = default)
    {
        var path = UriTemplateExpander.Expand("nfts/{id}/market_chart", new[] { ("id", id) });
        var qs = new QueryStringBuilder().Add("days", days);
        using var req = new HttpRequestMessage(HttpMethod.Get, path + qs.ToString());
        req.Options.Set(CoinGeckoRequestOptions.RequiredPlan, CoinGeckoPlan.Analyst);
        using var resp = await _http.SendAsync(req, HttpCompletionOption.ResponseHeadersRead, ct).ConfigureAwait(false);
        resp.EnsureSuccessStatusCode();
        var raw = await resp.Content.ReadFromJsonAsync(CoinGeckoJsonContext.Default.NftMarketChartRaw, ct).ConfigureAwait(false)
            ?? throw new InvalidOperationException($"CoinGecko returned empty body for /nfts/{id}/market_chart.");
        return MergeMarketChart(raw);
    }

    public async Task<IReadOnlyList<NftMarketChartPoint>> GetContractMarketChartAsync(
        string assetPlatformId, string contractAddress, int days, CancellationToken ct = default)
    {
        var path = UriTemplateExpander.Expand(
            "nfts/{asset_platform_id}/contract/{contract_address}/market_chart",
            [("asset_platform_id", assetPlatformId), ("contract_address", contractAddress)]);
        var qs = new QueryStringBuilder().Add("days", days);
        var raw = await _http.GetJsonAsync(path + qs, CoinGeckoJsonContext.Default.NftMarketChartRaw, ct, CoinGeckoPlan.Analyst).ConfigureAwait(false);
        return MergeMarketChart(raw);
    }

    public async Task<NftTickers> GetTickersAsync(string id, CancellationToken ct = default)
    {
        var path = UriTemplateExpander.Expand("nfts/{id}/tickers", new[] { ("id", id) });
        using var req = new HttpRequestMessage(HttpMethod.Get, path);
        req.Options.Set(CoinGeckoRequestOptions.RequiredPlan, CoinGeckoPlan.Analyst);
        using var resp = await _http.SendAsync(req, HttpCompletionOption.ResponseHeadersRead, ct).ConfigureAwait(false);
        resp.EnsureSuccessStatusCode();
        return await resp.Content.ReadFromJsonAsync(CoinGeckoJsonContext.Default.NftTickers, ct).ConfigureAwait(false)
            ?? throw new InvalidOperationException($"CoinGecko returned empty body for /nfts/{id}/tickers.");
    }

    public IAsyncEnumerable<NftListItem> EnumerateListAsync(int perPage = 100, CancellationToken ct = default)
    {
        return PaginationHelper.EnumerateAsync<NftListItem>(
            fetchPage: async (page, c) =>
                await GetListAsync(perPage, page, ct: c).ConfigureAwait(false),
            perPage: perPage,
            ct: ct);
    }

    public IAsyncEnumerable<NftMarket> EnumerateMarketsAsync(
        NftMarketsOptions? options = null, CancellationToken ct = default)
    {
        var baseOptions = options ?? new NftMarketsOptions();
        return PaginationHelper.EnumerateAsync<NftMarket>(
            fetchPage: async (page, c) =>
                await GetMarketsAsync(baseOptions with { Page = page }, c).ConfigureAwait(false),
            perPage: baseOptions.PerPage,
            ct: ct);
    }

    private static NftMarketChartPoint[] MergeMarketChart(NftMarketChartRaw raw)
    {
        // Series are aligned by index but can differ in length, so each lookup is bounds-checked.
        decimal?[][]?[] series =
        [
            raw.FloorPriceNative, raw.FloorPriceUsd, raw.MarketCapNative, raw.MarketCapUsd, raw.H24VolumeNative, raw.H24VolumeUsd,
        ];
        var result = new NftMarketChartPoint[series.Max(static s => s?.Length ?? 0)];
        for (var i = 0; i < result.Length; i++)
        {
            var rows = Array.ConvertAll(series, s => i < s?.Length ? s[i] : null);
            result[i] = new NftMarketChartPoint
            {
                Timestamp = DateTimeOffset.FromUnixTimeMilliseconds((long)(rows.FirstOrDefault(static r => r is not null)?[0] ?? 0m)),
                FloorPriceNative = rows[0]?[1],
                FloorPriceUsd = rows[1]?[1],
                MarketCapNative = rows[2]?[1],
                MarketCapUsd = rows[3]?[1],
                Volume24hNative = rows[4]?[1],
                Volume24hUsd = rows[5]?[1],
            };
        }

        return result;
    }
}

internal sealed class NftMarketChartRaw
{
    [JsonPropertyName("floor_price_usd")] public decimal?[][]? FloorPriceUsd { get; init; }
    [JsonPropertyName("floor_price_native")] public decimal?[][]? FloorPriceNative { get; init; }
    [JsonPropertyName("market_cap_native")] public decimal?[][]? MarketCapNative { get; init; }
    [JsonPropertyName("market_cap_usd")] public decimal?[][]? MarketCapUsd { get; init; }
    [JsonPropertyName("h24_volume_usd")] public decimal?[][]? H24VolumeUsd { get; init; }
    [JsonPropertyName("h24_volume_native")] public decimal?[][]? H24VolumeNative { get; init; }
}
