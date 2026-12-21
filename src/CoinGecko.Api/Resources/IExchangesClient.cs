using CoinGecko.Api.Models;

namespace CoinGecko.Api.Resources;

/// <summary>Sub-client for CoinGecko's Exchanges endpoints.</summary>
public interface IExchangesClient
{
    /// <summary>List of exchanges with summary data.</summary>
    Task<IReadOnlyList<Exchange>> GetAsync(ExchangesOptions? options = null, CancellationToken ct = default);

    /// <summary>Exchange id map, optionally filtered by status (<c>active</c> or <c>inactive</c>).</summary>
    Task<IReadOnlyList<ExchangeListItem>> GetListAsync(string? status = null, CancellationToken ct = default);

    /// <summary>Detail for one exchange (includes top-100 tickers).</summary>
    Task<ExchangeDetail> GetByIdAsync(string id, string? dexPairFormat = null, CancellationToken ct = default);

    /// <summary>Tickers traded on one exchange (paginated).</summary>
    Task<ExchangeTickers> GetTickersAsync(string id, ExchangeTickersOptions? options = null, CancellationToken ct = default);

    /// <summary>Historical BTC-volume time series for one exchange.</summary>
    Task<IReadOnlyList<ExchangeVolumeChartPoint>> GetVolumeChartAsync(string id, int days, CancellationToken ct = default);

    /// <summary>Historical BTC-volume time series for an arbitrary UNIX-seconds range.</summary>
    [RequiresPlan(CoinGeckoPlan.Analyst)]
    Task<IReadOnlyList<ExchangeVolumeChartPoint>> GetVolumeChartRangeAsync(
        string id, DateTimeOffset from, DateTimeOffset to, CancellationToken ct = default);

    /// <summary>Auto-paginates <see cref="GetAsync"/> yielding every <see cref="Exchange"/> across all pages.</summary>
    /// <param name="options">Query options; <c>Page</c> is managed automatically.</param>
    /// <param name="ct">Cancellation token.</param>
    IAsyncEnumerable<Exchange> EnumerateAsync(
        ExchangesOptions? options = null, CancellationToken ct = default);

    /// <summary>Auto-paginates <see cref="GetTickersAsync"/> yielding every <see cref="Ticker"/> across all pages.</summary>
    /// <param name="id">Exchange id.</param>
    /// <param name="options">Query options; <c>Page</c> is managed automatically.</param>
    /// <param name="ct">Cancellation token.</param>
    IAsyncEnumerable<Ticker> EnumerateTickersAsync(
        string id, ExchangeTickersOptions? options = null, CancellationToken ct = default);
}
