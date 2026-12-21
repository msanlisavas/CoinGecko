using CoinGecko.Api.Models;
using CoinGecko.Api.Models.Onchain;

namespace CoinGecko.Api.Resources;

/// <summary>Sub-client for CoinGecko's Onchain (GeckoTerminal) endpoints.</summary>
public interface IOnchainClient
{
    /// <summary>Returns all supported blockchain networks. <c>GET /onchain/networks</c></summary>
    Task<Network[]> GetNetworksAsync(int page = 1, CancellationToken ct = default);

    /// <summary>Returns DEXes on a given network. <c>GET /onchain/networks/{network}/dexes</c></summary>
    Task<Dex[]> GetDexesAsync(string network, int page = 1, CancellationToken ct = default);

    /// <summary>Returns historical DEX activity of a network (Enterprise). <c>GET /onchain/networks/{network}/stats_chart</c></summary>
    [RequiresPlan(CoinGeckoPlan.Enterprise)]
    Task<NetworkStatsChart> GetNetworkStatsChartAsync(string network, int? days = null, string? interval = null, CancellationToken ct = default);

    /// <summary>Returns a single pool by address. <c>GET /onchain/networks/{network}/pools/{address}</c></summary>
    Task<Pool> GetPoolAsync(string network, string address, OnchainPoolOptions? options = null, CancellationToken ct = default);

    /// <summary>Returns multiple pools by address. <c>GET /onchain/networks/{network}/pools/multi/{addresses}</c></summary>
    Task<Pool[]> GetPoolsMultiAsync(string network, IReadOnlyList<string> addresses, OnchainPoolOptions? options = null, CancellationToken ct = default);

    /// <summary>Returns global trending pools. <c>GET /onchain/networks/trending_pools</c></summary>
    Task<Pool[]> GetTrendingPoolsAsync(OnchainTrendingPoolsOptions? options = null, CancellationToken ct = default);

    /// <summary>Returns trending pools for a specific network. <c>GET /onchain/networks/{network}/trending_pools</c></summary>
    Task<Pool[]> GetTrendingPoolsByNetworkAsync(string network, OnchainTrendingPoolsOptions? options = null, CancellationToken ct = default);

    /// <summary>Returns top pools for a network. <c>GET /onchain/networks/{network}/pools</c></summary>
    Task<Pool[]> GetTopPoolsByNetworkAsync(string network, OnchainPoolsListOptions? options = null, CancellationToken ct = default);

    /// <summary>Returns top pools for a DEX on a network. <c>GET /onchain/networks/{network}/dexes/{dex}/pools</c></summary>
    Task<Pool[]> GetTopPoolsByDexAsync(string network, string dex, OnchainPoolsListOptions? options = null, CancellationToken ct = default);

    /// <summary>Returns newly created pools across all networks. <c>GET /onchain/networks/new_pools</c></summary>
    Task<Pool[]> GetNewPoolsAsync(OnchainPoolsListOptions? options = null, CancellationToken ct = default);

    /// <summary>Returns newly created pools on a specific network. <c>GET /onchain/networks/{network}/new_pools</c></summary>
    Task<Pool[]> GetNewPoolsByNetworkAsync(string network, OnchainPoolsListOptions? options = null, CancellationToken ct = default);

    /// <summary>Advanced pool filter (Analyst+). <c>GET /onchain/pools/megafilter</c></summary>
    [RequiresPlan(CoinGeckoPlan.Analyst)]
    Task<Pool[]> GetPoolsMegafilterAsync(OnchainMegafilterOptions options, CancellationToken ct = default);

    /// <summary>Returns trending search pools (Analyst+). <c>GET /onchain/pools/trending_search</c></summary>
    [RequiresPlan(CoinGeckoPlan.Analyst)]
    Task<Pool[]> GetTrendingSearchPoolsAsync(int? pools = null, IReadOnlyList<string>? include = null, CancellationToken ct = default);

    /// <summary>Returns token info for both tokens of a pool. <c>GET /onchain/networks/{network}/pools/{poolAddress}/info</c></summary>
    Task<OnchainTokenInfo[]> GetPoolInfoAsync(string network, string poolAddress, string? include = null, CancellationToken ct = default);

    /// <summary>Returns OHLCV data for a pool. <c>GET /onchain/networks/{network}/pools/{poolAddress}/ohlcv/{timeframe}</c></summary>
    Task<IReadOnlyList<OnchainOhlcv>> GetPoolOhlcvAsync(string network, string poolAddress, OnchainTimeframe timeframe, OnchainOhlcvOptions? options = null, CancellationToken ct = default);

    /// <summary>Returns recent trades for a pool. Lookback, cursor and page size options require Analyst. <c>GET /onchain/networks/{network}/pools/{poolAddress}/trades</c></summary>
    Task<CursorPage<OnchainTrade>> GetPoolTradesAsync(string network, string poolAddress, OnchainTradesOptions? options = null, CancellationToken ct = default);

    /// <summary>Returns trades for a pool within a time range (Analyst+). <c>GET /onchain/networks/{network}/pools/{poolAddress}/trades/range</c></summary>
    [RequiresPlan(CoinGeckoPlan.Analyst)]
    Task<CursorPage<OnchainTrade>> GetPoolTradesRangeAsync(string network, string poolAddress, DateTimeOffset from, DateTimeOffset to, OnchainTradesOptions? options = null, CancellationToken ct = default);

    /// <summary>Returns liquidity adds and removes on a pool (Analyst+). <c>GET /onchain/networks/{network}/pools/{poolAddress}/liquidity_events</c></summary>
    [RequiresPlan(CoinGeckoPlan.Analyst)]
    Task<CursorPage<OnchainLiquidityEvent>> GetPoolLiquidityEventsAsync(string network, string poolAddress, OnchainLiquidityEventsOptions? options = null, CancellationToken ct = default);

    /// <summary>Returns token prices on a network. <c>GET /onchain/simple/networks/{network}/token_price/{addresses}</c></summary>
    Task<OnchainTokenPrices> GetTokenPriceAsync(string network, IReadOnlyList<string> addresses, OnchainTokenPriceOptions? options = null, CancellationToken ct = default);

    /// <summary>Returns token prices across several networks (Enterprise). Each token is <c>network_id:address</c>. <c>GET /onchain/simple/token_price/multi</c></summary>
    [RequiresPlan(CoinGeckoPlan.Enterprise)]
    Task<OnchainTokenPrices> GetTokenPriceMultiNetworkAsync(IReadOnlyList<string> tokens, OnchainTokenPriceOptions? options = null, CancellationToken ct = default);

    /// <summary>Searches pools by query. <c>GET /onchain/search/pools</c></summary>
    Task<Pool[]> SearchPoolsAsync(string query, string? network = null, int page = 1, IReadOnlyList<string>? include = null, CancellationToken ct = default);

    /// <summary>Returns a single token by address. <c>GET /onchain/networks/{network}/tokens/{address}</c></summary>
    Task<OnchainToken> GetTokenAsync(string network, string address, OnchainTokenOptions? options = null, CancellationToken ct = default);

    /// <summary>Returns multiple tokens by address. <c>GET /onchain/networks/{network}/tokens/multi/{addresses}</c></summary>
    Task<OnchainToken[]> GetTokensMultiAsync(string network, IReadOnlyList<string> addresses, OnchainTokenOptions? options = null, CancellationToken ct = default);

    /// <summary>Returns up to 50 tokens across several networks (Enterprise). Each token is <c>network_id:address</c>. <c>GET /onchain/tokens/multi</c></summary>
    [RequiresPlan(CoinGeckoPlan.Enterprise)]
    Task<OnchainToken[]> GetTokensMultiNetworkAsync(IReadOnlyList<string> tokens, OnchainTokenOptions? options = null, CancellationToken ct = default);

    /// <summary>Returns pools for a token. <c>GET /onchain/networks/{network}/tokens/{tokenAddress}/pools</c></summary>
    Task<Pool[]> GetPoolsByTokenAsync(string network, string tokenAddress, OnchainPoolsListOptions? options = null, CancellationToken ct = default);

    /// <summary>Returns extended token info. <c>GET /onchain/networks/{network}/tokens/{address}/info</c></summary>
    Task<OnchainTokenInfo> GetTokenInfoAsync(string network, string address, CancellationToken ct = default);

    /// <summary>Returns recently updated token info. <c>GET /onchain/tokens/info_recently_updated</c></summary>
    Task<OnchainTokenInfo[]> GetRecentlyUpdatedTokensAsync(string? include = null, string? network = null, CancellationToken ct = default);

    /// <summary>Returns OHLCV data for a token (Analyst+). <c>GET /onchain/networks/{network}/tokens/{tokenAddress}/ohlcv/{timeframe}</c></summary>
    [RequiresPlan(CoinGeckoPlan.Analyst)]
    Task<IReadOnlyList<OnchainOhlcv>> GetTokenOhlcvAsync(string network, string tokenAddress, OnchainTimeframe timeframe, OnchainOhlcvOptions? options = null, CancellationToken ct = default);

    /// <summary>Returns recent trades for a token (Analyst+). <c>GET /onchain/networks/{network}/tokens/{tokenAddress}/trades</c></summary>
    [RequiresPlan(CoinGeckoPlan.Analyst)]
    Task<CursorPage<OnchainTrade>> GetTokenTradesAsync(string network, string tokenAddress, OnchainTradesOptions? options = null, CancellationToken ct = default);

    /// <summary>Returns trades for a token within a time range (Analyst+). <c>GET /onchain/networks/{network}/tokens/{tokenAddress}/trades/range</c></summary>
    [RequiresPlan(CoinGeckoPlan.Analyst)]
    Task<CursorPage<OnchainTrade>> GetTokenTradesRangeAsync(string network, string tokenAddress, DateTimeOffset from, DateTimeOffset to, OnchainTradesOptions? options = null, CancellationToken ct = default);

    /// <summary>Returns top traders for a token (Analyst+). <c>GET /onchain/networks/{networkId}/tokens/{tokenAddress}/top_traders</c></summary>
    [RequiresPlan(CoinGeckoPlan.Analyst)]
    Task<OnchainTopTraders> GetTopTradersAsync(string networkId, string tokenAddress, OnchainTopTradersOptions? options = null, CancellationToken ct = default);

    /// <summary>Returns top holders for a token, optionally with PnL details (Analyst+). <c>GET /onchain/networks/{network}/tokens/{address}/top_holders</c></summary>
    [RequiresPlan(CoinGeckoPlan.Analyst)]
    Task<OnchainTopHolders> GetTopHoldersAsync(string network, string address, OnchainTopHoldersOptions? options = null, CancellationToken ct = default);

    /// <summary>Returns the holder count chart for a token (Analyst+). Upstream accepts 7 days, 30 days or max. <c>GET /onchain/networks/{network}/tokens/{tokenAddress}/holders_chart</c></summary>
    [RequiresPlan(CoinGeckoPlan.Analyst)]
    Task<OnchainHoldersChart> GetHoldersChartAsync(string network, string tokenAddress, MarketChartRange days, CancellationToken ct = default);

    /// <summary>Returns onchain categories (Analyst+). <c>GET /onchain/categories</c></summary>
    [RequiresPlan(CoinGeckoPlan.Analyst)]
    Task<OnchainCategory[]> GetCategoriesAsync(OnchainCategoriesOptions? options = null, CancellationToken ct = default);

    /// <summary>Returns pools for an onchain category (Analyst+). <c>GET /onchain/categories/{categoryId}/pools</c></summary>
    [RequiresPlan(CoinGeckoPlan.Analyst)]
    Task<Pool[]> GetCategoryPoolsAsync(string categoryId, OnchainPoolsListOptions? options = null, CancellationToken ct = default);

    /// <summary>Returns the token balances of a wallet (Analyst+). <c>GET /onchain/wallets/{address}/balances</c></summary>
    [RequiresPlan(CoinGeckoPlan.Analyst)]
    Task<WalletBalances> GetWalletBalancesAsync(string address, IReadOnlyList<string> networks, WalletBalancesOptions? options = null, CancellationToken ct = default);

    /// <summary>Returns the realized and unrealized PnL of a wallet (Analyst+). <c>GET /onchain/wallets/{address}/pnl</c></summary>
    [RequiresPlan(CoinGeckoPlan.Analyst)]
    Task<WalletPnl> GetWalletPnlAsync(string address, IReadOnlyList<string> networks, WalletPnlOptions? options = null, CancellationToken ct = default);

    /// <summary>Returns the daily realized PnL history of a wallet (Analyst+). <c>GET /onchain/wallets/{address}/pnl_chart</c></summary>
    [RequiresPlan(CoinGeckoPlan.Analyst)]
    Task<WalletPnlChart> GetWalletPnlChartAsync(string address, IReadOnlyList<string> networks, int? days = null, string? interval = null, CancellationToken ct = default);

    /// <summary>Returns token transfers of a wallet on a network (Analyst+). <c>GET /onchain/networks/{network}/wallets/{address}/transfers</c></summary>
    [RequiresPlan(CoinGeckoPlan.Analyst)]
    Task<CursorPage<WalletTransfer>> GetWalletTransfersAsync(string network, string address, WalletTransfersOptions? options = null, CancellationToken ct = default);

    /// <summary>Returns trades of a wallet on a network (Analyst+). <c>GET /onchain/networks/{network}/wallets/{address}/trades</c></summary>
    [RequiresPlan(CoinGeckoPlan.Analyst)]
    Task<CursorPage<OnchainTrade>> GetWalletTradesAsync(string network, string address, WalletTradesOptions? options = null, CancellationToken ct = default);

    /// <summary>Follows the cursor of <see cref="GetPoolTradesAsync"/>, yielding every item. Starts at <c>Cursor</c> when it is set.</summary>
    [RequiresPlan(CoinGeckoPlan.Analyst)]
    IAsyncEnumerable<OnchainTrade> EnumeratePoolTradesAsync(string network, string poolAddress, OnchainTradesOptions? options = null, CancellationToken ct = default);

    /// <summary>Follows the cursor of <see cref="GetPoolTradesRangeAsync"/>, yielding every item. Starts at <c>Cursor</c> when it is set.</summary>
    [RequiresPlan(CoinGeckoPlan.Analyst)]
    IAsyncEnumerable<OnchainTrade> EnumeratePoolTradesRangeAsync(string network, string poolAddress, DateTimeOffset from, DateTimeOffset to, OnchainTradesOptions? options = null, CancellationToken ct = default);

    /// <summary>Follows the cursor of <see cref="GetPoolLiquidityEventsAsync"/>, yielding every item. Starts at <c>Cursor</c> when it is set.</summary>
    [RequiresPlan(CoinGeckoPlan.Analyst)]
    IAsyncEnumerable<OnchainLiquidityEvent> EnumeratePoolLiquidityEventsAsync(string network, string poolAddress, OnchainLiquidityEventsOptions? options = null, CancellationToken ct = default);

    /// <summary>Follows the cursor of <see cref="GetTokenTradesAsync"/>, yielding every item. Starts at <c>Cursor</c> when it is set.</summary>
    [RequiresPlan(CoinGeckoPlan.Analyst)]
    IAsyncEnumerable<OnchainTrade> EnumerateTokenTradesAsync(string network, string tokenAddress, OnchainTradesOptions? options = null, CancellationToken ct = default);

    /// <summary>Follows the cursor of <see cref="GetTokenTradesRangeAsync"/>, yielding every item. Starts at <c>Cursor</c> when it is set.</summary>
    [RequiresPlan(CoinGeckoPlan.Analyst)]
    IAsyncEnumerable<OnchainTrade> EnumerateTokenTradesRangeAsync(string network, string tokenAddress, DateTimeOffset from, DateTimeOffset to, OnchainTradesOptions? options = null, CancellationToken ct = default);

    /// <summary>Follows the cursor of <see cref="GetWalletTransfersAsync"/>, yielding every item. Starts at <c>Cursor</c> when it is set.</summary>
    [RequiresPlan(CoinGeckoPlan.Analyst)]
    IAsyncEnumerable<WalletTransfer> EnumerateWalletTransfersAsync(string network, string address, WalletTransfersOptions? options = null, CancellationToken ct = default);

    /// <summary>Follows the cursor of <see cref="GetWalletTradesAsync"/>, yielding every item. Starts at <c>Cursor</c> when it is set.</summary>
    [RequiresPlan(CoinGeckoPlan.Analyst)]
    IAsyncEnumerable<OnchainTrade> EnumerateWalletTradesAsync(string network, string address, WalletTradesOptions? options = null, CancellationToken ct = default);

    /// <summary>Auto-paginates <see cref="GetTrendingPoolsAsync"/> yielding every <see cref="Pool"/> across all pages.</summary>
    /// <param name="options">Query options; <c>Page</c> is managed automatically.</param>
    /// <param name="ct">Cancellation token.</param>
    IAsyncEnumerable<Pool> EnumerateTrendingPoolsAsync(
        OnchainTrendingPoolsOptions? options = null, CancellationToken ct = default);

    /// <summary>Auto-paginates <see cref="GetTopPoolsByNetworkAsync"/> yielding every <see cref="Pool"/> across all pages.</summary>
    /// <param name="network">Blockchain network slug.</param>
    /// <param name="options">Query options; <c>Page</c> is managed automatically.</param>
    /// <param name="ct">Cancellation token.</param>
    IAsyncEnumerable<Pool> EnumerateTopPoolsByNetworkAsync(
        string network, OnchainPoolsListOptions? options = null, CancellationToken ct = default);

    /// <summary>Auto-paginates <see cref="GetNewPoolsAsync"/> yielding every <see cref="Pool"/> across all pages.</summary>
    /// <param name="options">Query options; <c>Page</c> is managed automatically.</param>
    /// <param name="ct">Cancellation token.</param>
    IAsyncEnumerable<Pool> EnumerateNewPoolsAsync(
        OnchainPoolsListOptions? options = null, CancellationToken ct = default);
}
