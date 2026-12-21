using CoinGecko.Api.Models;

namespace CoinGecko.Api.Resources;

/// <summary>Sub-client for CoinGecko's Real World Assets (tokenized stocks, commodities and ETFs) endpoints.</summary>
public interface IRwasClient
{
    /// <summary>Returns the id map of supported RWAs. <c>GET /rwas/list</c></summary>
    Task<IReadOnlyList<RwaListItem>> GetListAsync(string? assetType = null, CancellationToken ct = default);

    /// <summary>Returns RWAs with their tokenized market data. <c>GET /rwas/markets</c></summary>
    Task<IReadOnlyList<RwaMarket>> GetMarketsAsync(RwaMarketsOptions? options = null, CancellationToken ct = default);

    /// <summary>Returns detail for one RWA. <c>GET /rwas/{id}</c></summary>
    Task<Rwa> GetAsync(string id, RwaDetailOptions? options = null, CancellationToken ct = default);

    /// <summary>Returns tickers for the tokenized versions of an RWA (Basic+). <c>GET /rwas/{id}/tickers</c></summary>
    [RequiresPlan(CoinGeckoPlan.Basic)]
    Task<RwaTickers> GetTickersAsync(string id, RwaTickersOptions? options = null, CancellationToken ct = default);

    /// <summary>Returns historical tokenized price, market cap and volume for an RWA (Basic+). <c>GET /rwas/{id}/market_chart</c></summary>
    [RequiresPlan(CoinGeckoPlan.Basic)]
    Task<RwaMarketChart> GetMarketChartAsync(string id, MarketChartRange days, string? interval = null, string? precision = null, CancellationToken ct = default);

    /// <summary>Returns the id map of RWA issuers. <c>GET /rwas/issuers/list</c></summary>
    Task<IReadOnlyList<RwaIssuerListItem>> GetIssuerListAsync(CancellationToken ct = default);

    /// <summary>Returns detail for one RWA issuer. <c>GET /rwas/issuers/{id}</c></summary>
    Task<RwaIssuer> GetIssuerAsync(string id, CancellationToken ct = default);

    /// <summary>Auto-paginates <see cref="GetMarketsAsync"/>; <c>Page</c> is managed automatically.</summary>
    IAsyncEnumerable<RwaMarket> EnumerateMarketsAsync(RwaMarketsOptions? options = null, CancellationToken ct = default);
}
