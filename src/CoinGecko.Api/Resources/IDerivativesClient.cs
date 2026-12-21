using CoinGecko.Api.Models;

namespace CoinGecko.Api.Resources;

/// <summary>Sub-client for CoinGecko's Derivatives endpoints.</summary>
public interface IDerivativesClient
{
    /// <summary>Paginated list of derivatives tickers. Upstream returns 100 per page by default.</summary>
    Task<IReadOnlyList<Derivative>> GetTickersAsync(DerivativeTickersOptions? options = null, CancellationToken ct = default);

    /// <summary>Paginated list of derivatives exchanges.</summary>
    Task<IReadOnlyList<DerivativeExchange>> GetExchangesAsync(
        DerivativeExchangesOptions? options = null, CancellationToken ct = default);

    /// <summary>Detail for a single derivatives exchange, optionally with all tickers or only the unexpired ones.</summary>
    Task<DerivativeExchangeDetail> GetExchangeAsync(
        string id, bool includeTickers = false, bool unexpiredTickersOnly = false, CancellationToken ct = default);

    /// <summary>ID map of derivatives exchanges.</summary>
    Task<IReadOnlyList<DerivativeExchangeListItem>> GetExchangeListAsync(CancellationToken ct = default);

    /// <summary>Auto-paginates <see cref="GetExchangesAsync"/> yielding every <see cref="DerivativeExchange"/> across all pages.</summary>
    /// <param name="options">Query options; <c>Page</c> is managed automatically.</param>
    /// <param name="ct">Cancellation token.</param>
    IAsyncEnumerable<DerivativeExchange> EnumerateExchangesAsync(
        DerivativeExchangesOptions? options = null, CancellationToken ct = default);

    /// <summary>Returns the id map of assets that underlie derivatives contracts. <c>GET /derivatives/underlyings/list</c></summary>
    Task<IReadOnlyList<DerivativeUnderlyingListItem>> GetUnderlyingListAsync(string? underlyingType = null, CancellationToken ct = default);

    /// <summary>Returns aggregated open interest, funding and volume per underlying asset (Analyst+). <c>GET /derivatives/underlyings</c></summary>
    [RequiresPlan(CoinGeckoPlan.Analyst)]
    Task<IReadOnlyList<DerivativeUnderlying>> GetUnderlyingsAsync(DerivativeUnderlyingsOptions? options = null, CancellationToken ct = default);

    /// <summary>Returns the estimated liquidation heatmap of a USDT perpetual (Analyst+, beta upstream). <c>GET /derivatives/liquidation_heatmap</c></summary>
    [RequiresPlan(CoinGeckoPlan.Analyst)]
    Task<LiquidationHeatmap> GetLiquidationHeatmapAsync(string exchangeId, string coinId, string? model = null, string? duration = null, CancellationToken ct = default);

    /// <summary>Returns the estimated liquidation levels still open on a USDT perpetual (Analyst+, beta upstream). <c>GET /derivatives/liquidation_map</c></summary>
    [RequiresPlan(CoinGeckoPlan.Analyst)]
    Task<LiquidationMap> GetLiquidationMapAsync(string exchangeId, string coinId, string? model = null, string? duration = null, CancellationToken ct = default);

    /// <summary>Auto-paginates <see cref="GetTickersAsync"/>; <c>Page</c> is managed automatically.</summary>
    IAsyncEnumerable<Derivative> EnumerateTickersAsync(DerivativeTickersOptions? options = null, CancellationToken ct = default);
}
