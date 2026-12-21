using CoinGecko.Api.Internal;
using CoinGecko.Api.Models;
using CoinGecko.Api.Models.Onchain;
using CoinGecko.Api.Serialization;

namespace CoinGecko.Api.Resources;

internal sealed class OnchainClient(HttpClient http) : IOnchainClient
{
    private readonly HttpClient _http = http;

    public Task<Network[]> GetNetworksAsync(int page = 1, CancellationToken ct = default)
    {
        var qs = new QueryStringBuilder()
            .Add("page", page);
        return _http.GetDataAsync("onchain/networks" + qs, CoinGeckoJsonContext.Default.JsonApiResponseNetworkArray, ct);
    }

    public Task<Dex[]> GetDexesAsync(string network, int page = 1, CancellationToken ct = default)
    {
        var path = UriTemplateExpander.Expand("onchain/networks/{network}/dexes", [("network", network)]);
        var qs = new QueryStringBuilder()
            .Add("page", page);
        return _http.GetDataAsync(path + qs, CoinGeckoJsonContext.Default.JsonApiResponseDexArray, ct);
    }

    public Task<NetworkStatsChart> GetNetworkStatsChartAsync(string network, int? days = null, string? interval = null, CancellationToken ct = default)
    {
        var path = UriTemplateExpander.Expand("onchain/networks/{network}/stats_chart", [("network", network)]);
        var qs = new QueryStringBuilder()
            .Add("days", days)
            .Add("interval", interval);
        return _http.GetDataAsync(path + qs, CoinGeckoJsonContext.Default.JsonApiResponseNetworkStatsChart, ct, CoinGeckoPlan.Enterprise);
    }

    public Task<Pool> GetPoolAsync(string network, string address, OnchainPoolOptions? options = null, CancellationToken ct = default)
    {
        var path = UriTemplateExpander.Expand("onchain/networks/{network}/pools/{address}", [("network", network), ("address", address)]);
        var qs = new QueryStringBuilder()
            .AddList("include", options?.Include)
            .AddFlag("include_volume_breakdown", options?.IncludeVolumeBreakdown)
            .AddFlag("include_composition", options?.IncludeComposition);
        return _http.GetDataAsync(path + qs, CoinGeckoJsonContext.Default.JsonApiResponsePool, ct);
    }

    public Task<Pool[]> GetPoolsMultiAsync(string network, IReadOnlyList<string> addresses, OnchainPoolOptions? options = null, CancellationToken ct = default)
    {
        var path = UriTemplateExpander.Expand("onchain/networks/{network}/pools/multi/{addresses}", [("network", network), ("addresses", string.Join(",", addresses))]);
        var qs = new QueryStringBuilder()
            .AddList("include", options?.Include)
            .AddFlag("include_volume_breakdown", options?.IncludeVolumeBreakdown)
            .AddFlag("include_composition", options?.IncludeComposition);
        return _http.GetDataAsync(path + qs, CoinGeckoJsonContext.Default.JsonApiResponsePoolArray, ct);
    }

    public Task<Pool[]> GetTrendingPoolsAsync(OnchainTrendingPoolsOptions? options = null, CancellationToken ct = default)
    {
        var qs = new QueryStringBuilder()
            .AddList("include", options?.Include)
            .Add("page", options?.Page)
            .Add("duration", options?.Duration)
            .AddFlag("include_gt_community_data", options?.IncludeGtCommunityData);
        return _http.GetDataAsync("onchain/networks/trending_pools" + qs, CoinGeckoJsonContext.Default.JsonApiResponsePoolArray, ct);
    }

    public Task<Pool[]> GetTrendingPoolsByNetworkAsync(string network, OnchainTrendingPoolsOptions? options = null, CancellationToken ct = default)
    {
        var path = UriTemplateExpander.Expand("onchain/networks/{network}/trending_pools", [("network", network)]);
        var qs = new QueryStringBuilder()
            .AddList("include", options?.Include)
            .Add("page", options?.Page)
            .Add("duration", options?.Duration)
            .AddFlag("include_gt_community_data", options?.IncludeGtCommunityData);
        return _http.GetDataAsync(path + qs, CoinGeckoJsonContext.Default.JsonApiResponsePoolArray, ct);
    }

    public Task<Pool[]> GetTopPoolsByNetworkAsync(string network, OnchainPoolsListOptions? options = null, CancellationToken ct = default)
    {
        var path = UriTemplateExpander.Expand("onchain/networks/{network}/pools", [("network", network)]);
        var qs = new QueryStringBuilder()
            .AddList("include", options?.Include)
            .Add("page", options?.Page)
            .Add("sort", options?.Sort)
            .AddFlag("include_gt_community_data", options?.IncludeGtCommunityData);
        return _http.GetDataAsync(path + qs, CoinGeckoJsonContext.Default.JsonApiResponsePoolArray, ct);
    }

    public Task<Pool[]> GetTopPoolsByDexAsync(string network, string dex, OnchainPoolsListOptions? options = null, CancellationToken ct = default)
    {
        var path = UriTemplateExpander.Expand("onchain/networks/{network}/dexes/{dex}/pools", [("network", network), ("dex", dex)]);
        var qs = new QueryStringBuilder()
            .AddList("include", options?.Include)
            .Add("page", options?.Page)
            .Add("sort", options?.Sort)
            .AddFlag("include_gt_community_data", options?.IncludeGtCommunityData);
        return _http.GetDataAsync(path + qs, CoinGeckoJsonContext.Default.JsonApiResponsePoolArray, ct);
    }

    public Task<Pool[]> GetNewPoolsAsync(OnchainPoolsListOptions? options = null, CancellationToken ct = default)
    {
        var qs = new QueryStringBuilder()
            .AddList("include", options?.Include)
            .Add("page", options?.Page)
            .AddFlag("include_gt_community_data", options?.IncludeGtCommunityData);
        return _http.GetDataAsync("onchain/networks/new_pools" + qs, CoinGeckoJsonContext.Default.JsonApiResponsePoolArray, ct);
    }

    public Task<Pool[]> GetNewPoolsByNetworkAsync(string network, OnchainPoolsListOptions? options = null, CancellationToken ct = default)
    {
        var path = UriTemplateExpander.Expand("onchain/networks/{network}/new_pools", [("network", network)]);
        var qs = new QueryStringBuilder()
            .AddList("include", options?.Include)
            .Add("page", options?.Page)
            .AddFlag("include_gt_community_data", options?.IncludeGtCommunityData);
        return _http.GetDataAsync(path + qs, CoinGeckoJsonContext.Default.JsonApiResponsePoolArray, ct);
    }

    public Task<Pool[]> GetPoolsMegafilterAsync(OnchainMegafilterOptions options, CancellationToken ct = default)
    {
        var qs = new QueryStringBuilder()
            .AddList("networks", options.Networks)
            .AddList("dexes", options.Dexes)
            .AddList("quote_token_addresses", options.QuoteTokenAddresses)
            .Add("quote_token_preset", options.QuoteTokenPreset)
            .AddList("include", options.Include)
            .Add("sort", options.Sort)
            .Add("page", options.Page)
            .AddList("checks", options.Checks)
            .AddFlag("include_unknown_honeypot_tokens", options.IncludeUnknownHoneypotTokens)
            .Add("fdv_usd_min", options.FdvUsdMin)
            .Add("fdv_usd_max", options.FdvUsdMax)
            .Add("reserve_in_usd_min", options.ReserveInUsdMin)
            .Add("reserve_in_usd_max", options.ReserveInUsdMax)
            .Add("h24_volume_usd_min", options.H24VolumeUsdMin)
            .Add("h24_volume_usd_max", options.H24VolumeUsdMax)
            .Add("pool_created_hour_min", options.PoolCreatedHourMin)
            .Add("pool_created_hour_max", options.PoolCreatedHourMax)
            .Add("tx_count_min", options.TxCountMin)
            .Add("tx_count_max", options.TxCountMax)
            .Add("tx_count_duration", options.TxCountDuration)
            .Add("buys_min", options.BuysMin)
            .Add("buys_max", options.BuysMax)
            .Add("buys_duration", options.BuysDuration)
            .Add("sells_min", options.SellsMin)
            .Add("sells_max", options.SellsMax)
            .Add("sells_duration", options.SellsDuration)
            .Add("price_change_percentage_min", options.PriceChangePercentageMin)
            .Add("price_change_percentage_max", options.PriceChangePercentageMax)
            .Add("price_change_percentage_duration", options.PriceChangePercentageDuration)
            .Add("buy_tax_percentage_min", options.BuyTaxPercentageMin)
            .Add("buy_tax_percentage_max", options.BuyTaxPercentageMax)
            .Add("sell_tax_percentage_min", options.SellTaxPercentageMin)
            .Add("sell_tax_percentage_max", options.SellTaxPercentageMax)
            .Add("holder_count_min", options.HolderCountMin)
            .Add("holder_count_max", options.HolderCountMax)
            .Add("top_10_holders_percentage_min", options.Top10HoldersPercentageMin)
            .Add("top_10_holders_percentage_max", options.Top10HoldersPercentageMax);
        return _http.GetDataAsync("onchain/pools/megafilter" + qs, CoinGeckoJsonContext.Default.JsonApiResponsePoolArray, ct, CoinGeckoPlan.Analyst);
    }

    public Task<Pool[]> GetTrendingSearchPoolsAsync(int? pools = null, IReadOnlyList<string>? include = null, CancellationToken ct = default)
    {
        var qs = new QueryStringBuilder()
            .Add("pools", pools)
            .AddList("include", include);
        return _http.GetDataAsync("onchain/pools/trending_search" + qs, CoinGeckoJsonContext.Default.JsonApiResponsePoolArray, ct, CoinGeckoPlan.Analyst);
    }

    public Task<OnchainTokenInfo[]> GetPoolInfoAsync(string network, string poolAddress, string? include = null, CancellationToken ct = default)
    {
        var path = UriTemplateExpander.Expand("onchain/networks/{network}/pools/{poolAddress}/info", [("network", network), ("poolAddress", poolAddress)]);
        var qs = new QueryStringBuilder()
            .Add("include", include);
        return _http.GetDataAsync(path + qs, CoinGeckoJsonContext.Default.JsonApiResponseOnchainTokenInfoArray, ct);
    }

    public Task<IReadOnlyList<OnchainOhlcv>> GetPoolOhlcvAsync(string network, string poolAddress, OnchainTimeframe timeframe, OnchainOhlcvOptions? options = null, CancellationToken ct = default)
    {
        var path = UriTemplateExpander.Expand("onchain/networks/{network}/pools/{poolAddress}/ohlcv/{timeframe}", [("network", network), ("poolAddress", poolAddress), ("timeframe", timeframe.ToString().ToLowerInvariant())]);
        var qs = new QueryStringBuilder()
            .Add("aggregate", options?.Aggregate)
            .Add("limit", options?.Limit)
            .AddUnixSeconds("before_timestamp", options?.BeforeTimestamp)
            .Add("currency", options?.Currency)
            .AddFlag("include_empty_intervals", options?.IncludeEmptyIntervals)
            .Add("token", options?.Token);
        return GetOhlcvAsync(path + qs, ct);
    }

    public Task<CursorPage<OnchainTrade>> GetPoolTradesAsync(string network, string poolAddress, OnchainTradesOptions? options = null, CancellationToken ct = default)
    {
        var path = UriTemplateExpander.Expand("onchain/networks/{network}/pools/{poolAddress}/trades", [("network", network), ("poolAddress", poolAddress)]);
        var qs = new QueryStringBuilder()
            .Add("trade_volume_in_usd_greater_than", options?.MinVolumeUsd)
            .Add("token", options?.Token)
            .Add("trading_period", options?.TradingPeriod)
            .AddFlag("include_anomalous", options?.IncludeAnomalous)
            .Add("cursor", options?.Cursor)
            .Add("per_page", options?.PerPage);
        return _http.GetCursorPageAsync(path + qs, CoinGeckoJsonContext.Default.JsonApiResponseOnchainTradeArray, ct, options is { TradingPeriod: not null } or { Cursor: not null } or { PerPage: not null } ? CoinGeckoPlan.Analyst : null);
    }

    public Task<CursorPage<OnchainTrade>> GetPoolTradesRangeAsync(string network, string poolAddress, DateTimeOffset from, DateTimeOffset to, OnchainTradesOptions? options = null, CancellationToken ct = default)
    {
        var path = UriTemplateExpander.Expand("onchain/networks/{network}/pools/{poolAddress}/trades/range", [("network", network), ("poolAddress", poolAddress)]);
        var qs = new QueryStringBuilder()
            .AddUnixSeconds("from", from)
            .AddUnixSeconds("to", to)
            .Add("trade_volume_in_usd_greater_than", options?.MinVolumeUsd)
            .Add("token", options?.Token)
            .AddFlag("include_anomalous", options?.IncludeAnomalous)
            .Add("cursor", options?.Cursor)
            .Add("per_page", options?.PerPage);
        return _http.GetCursorPageAsync(path + qs, CoinGeckoJsonContext.Default.JsonApiResponseOnchainTradeArray, ct, CoinGeckoPlan.Analyst);
    }

    public Task<CursorPage<OnchainLiquidityEvent>> GetPoolLiquidityEventsAsync(string network, string poolAddress, OnchainLiquidityEventsOptions? options = null, CancellationToken ct = default)
    {
        var path = UriTemplateExpander.Expand("onchain/networks/{network}/pools/{poolAddress}/liquidity_events", [("network", network), ("poolAddress", poolAddress)]);
        var qs = new QueryStringBuilder()
            .Add("kind", options?.Kind)
            .Add("volume_in_usd_greater_than", options?.MinVolumeUsd)
            .Add("cursor", options?.Cursor)
            .Add("per_page", options?.PerPage);
        return _http.GetCursorPageAsync(path + qs, CoinGeckoJsonContext.Default.JsonApiResponseOnchainLiquidityEventArray, ct, CoinGeckoPlan.Analyst);
    }

    public Task<OnchainTokenPrices> GetTokenPriceAsync(string network, IReadOnlyList<string> addresses, OnchainTokenPriceOptions? options = null, CancellationToken ct = default)
    {
        var path = UriTemplateExpander.Expand("onchain/simple/networks/{network}/token_price/{addresses}", [("network", network), ("addresses", string.Join(",", addresses))]);
        var qs = new QueryStringBuilder()
            .AddFlag("include_market_cap", options?.IncludeMarketCap)
            .AddFlag("mcap_fdv_fallback", options?.McapFdvFallback)
            .AddFlag("include_24hr_vol", options?.Include24hrVol)
            .AddFlag("include_24hr_price_change", options?.Include24hrPriceChange)
            .AddFlag("include_total_reserve_in_usd", options?.IncludeTotalReserveInUsd)
            .AddFlag("include_inactive_source", options?.IncludeInactiveSource);
        return _http.GetDataAsync(path + qs, CoinGeckoJsonContext.Default.JsonApiResponseOnchainTokenPrices, ct);
    }

    public Task<OnchainTokenPrices> GetTokenPriceMultiNetworkAsync(IReadOnlyList<string> tokens, OnchainTokenPriceOptions? options = null, CancellationToken ct = default)
    {
        var qs = new QueryStringBuilder()
            .AddList("tokens", tokens)
            .AddFlag("include_market_cap", options?.IncludeMarketCap)
            .AddFlag("mcap_fdv_fallback", options?.McapFdvFallback)
            .AddFlag("include_24hr_vol", options?.Include24hrVol)
            .AddFlag("include_24hr_price_change", options?.Include24hrPriceChange)
            .AddFlag("include_total_reserve_in_usd", options?.IncludeTotalReserveInUsd)
            .AddFlag("include_inactive_source", options?.IncludeInactiveSource);
        return _http.GetDataAsync("onchain/simple/token_price/multi" + qs, CoinGeckoJsonContext.Default.JsonApiResponseOnchainTokenPrices, ct, CoinGeckoPlan.Enterprise);
    }

    public Task<Pool[]> SearchPoolsAsync(string query, string? network = null, int page = 1, IReadOnlyList<string>? include = null, CancellationToken ct = default)
    {
        var qs = new QueryStringBuilder()
            .Add("query", query)
            .Add("network", network)
            .Add("page", page)
            .AddList("include", include);
        return _http.GetDataAsync("onchain/search/pools" + qs, CoinGeckoJsonContext.Default.JsonApiResponsePoolArray, ct);
    }

    public Task<OnchainToken> GetTokenAsync(string network, string address, OnchainTokenOptions? options = null, CancellationToken ct = default)
    {
        var path = UriTemplateExpander.Expand("onchain/networks/{network}/tokens/{address}", [("network", network), ("address", address)]);
        var qs = new QueryStringBuilder()
            .AddList("include", options?.Include)
            .AddFlag("include_composition", options?.IncludeComposition)
            .AddFlag("include_inactive_source", options?.IncludeInactiveSource);
        return _http.GetDataAsync(path + qs, CoinGeckoJsonContext.Default.JsonApiResponseOnchainToken, ct);
    }

    public Task<OnchainToken[]> GetTokensMultiAsync(string network, IReadOnlyList<string> addresses, OnchainTokenOptions? options = null, CancellationToken ct = default)
    {
        var path = UriTemplateExpander.Expand("onchain/networks/{network}/tokens/multi/{addresses}", [("network", network), ("addresses", string.Join(",", addresses))]);
        var qs = new QueryStringBuilder()
            .AddList("include", options?.Include)
            .AddFlag("include_composition", options?.IncludeComposition)
            .AddFlag("include_inactive_source", options?.IncludeInactiveSource);
        return _http.GetDataAsync(path + qs, CoinGeckoJsonContext.Default.JsonApiResponseOnchainTokenArray, ct);
    }

    public Task<OnchainToken[]> GetTokensMultiNetworkAsync(IReadOnlyList<string> tokens, OnchainTokenOptions? options = null, CancellationToken ct = default)
    {
        var qs = new QueryStringBuilder()
            .AddList("tokens", tokens)
            .AddList("include", options?.Include)
            .AddFlag("include_composition", options?.IncludeComposition)
            .AddFlag("include_inactive_source", options?.IncludeInactiveSource);
        return _http.GetDataAsync("onchain/tokens/multi" + qs, CoinGeckoJsonContext.Default.JsonApiResponseOnchainTokenArray, ct, CoinGeckoPlan.Enterprise);
    }

    public Task<Pool[]> GetPoolsByTokenAsync(string network, string tokenAddress, OnchainPoolsListOptions? options = null, CancellationToken ct = default)
    {
        var path = UriTemplateExpander.Expand("onchain/networks/{network}/tokens/{tokenAddress}/pools", [("network", network), ("tokenAddress", tokenAddress)]);
        var qs = new QueryStringBuilder()
            .AddList("include", options?.Include)
            .Add("page", options?.Page)
            .Add("sort", options?.Sort)
            .AddFlag("include_gt_community_data", options?.IncludeGtCommunityData)
            .AddFlag("include_inactive_source", options?.IncludeInactiveSource);
        return _http.GetDataAsync(path + qs, CoinGeckoJsonContext.Default.JsonApiResponsePoolArray, ct);
    }

    public Task<OnchainTokenInfo> GetTokenInfoAsync(string network, string address, CancellationToken ct = default)
    {
        var path = UriTemplateExpander.Expand("onchain/networks/{network}/tokens/{address}/info", [("network", network), ("address", address)]);
        return _http.GetDataAsync(path, CoinGeckoJsonContext.Default.JsonApiResponseOnchainTokenInfo, ct);
    }

    public Task<OnchainTokenInfo[]> GetRecentlyUpdatedTokensAsync(string? include = null, string? network = null, CancellationToken ct = default)
    {
        var qs = new QueryStringBuilder()
            .Add("include", include)
            .Add("network", network);
        return _http.GetDataAsync("onchain/tokens/info_recently_updated" + qs, CoinGeckoJsonContext.Default.JsonApiResponseOnchainTokenInfoArray, ct);
    }

    public Task<IReadOnlyList<OnchainOhlcv>> GetTokenOhlcvAsync(string network, string tokenAddress, OnchainTimeframe timeframe, OnchainOhlcvOptions? options = null, CancellationToken ct = default)
    {
        var path = UriTemplateExpander.Expand("onchain/networks/{network}/tokens/{tokenAddress}/ohlcv/{timeframe}", [("network", network), ("tokenAddress", tokenAddress), ("timeframe", timeframe.ToString().ToLowerInvariant())]);
        var qs = new QueryStringBuilder()
            .Add("aggregate", options?.Aggregate)
            .Add("limit", options?.Limit)
            .AddUnixSeconds("before_timestamp", options?.BeforeTimestamp)
            .Add("currency", options?.Currency)
            .AddFlag("include_empty_intervals", options?.IncludeEmptyIntervals)
            .AddFlag("include_inactive_source", options?.IncludeInactiveSource);
        return GetOhlcvAsync(path + qs, ct, CoinGeckoPlan.Analyst);
    }

    public Task<CursorPage<OnchainTrade>> GetTokenTradesAsync(string network, string tokenAddress, OnchainTradesOptions? options = null, CancellationToken ct = default)
    {
        var path = UriTemplateExpander.Expand("onchain/networks/{network}/tokens/{tokenAddress}/trades", [("network", network), ("tokenAddress", tokenAddress)]);
        var qs = new QueryStringBuilder()
            .Add("trade_volume_in_usd_greater_than", options?.MinVolumeUsd)
            .Add("trading_period", options?.TradingPeriod)
            .AddFlag("include_anomalous", options?.IncludeAnomalous)
            .Add("cursor", options?.Cursor)
            .Add("per_page", options?.PerPage);
        return _http.GetCursorPageAsync(path + qs, CoinGeckoJsonContext.Default.JsonApiResponseOnchainTradeArray, ct, CoinGeckoPlan.Analyst);
    }

    public Task<CursorPage<OnchainTrade>> GetTokenTradesRangeAsync(string network, string tokenAddress, DateTimeOffset from, DateTimeOffset to, OnchainTradesOptions? options = null, CancellationToken ct = default)
    {
        var path = UriTemplateExpander.Expand("onchain/networks/{network}/tokens/{tokenAddress}/trades/range", [("network", network), ("tokenAddress", tokenAddress)]);
        var qs = new QueryStringBuilder()
            .AddUnixSeconds("from", from)
            .AddUnixSeconds("to", to)
            .Add("trade_volume_in_usd_greater_than", options?.MinVolumeUsd)
            .AddFlag("include_anomalous", options?.IncludeAnomalous)
            .Add("cursor", options?.Cursor)
            .Add("per_page", options?.PerPage);
        return _http.GetCursorPageAsync(path + qs, CoinGeckoJsonContext.Default.JsonApiResponseOnchainTradeArray, ct, CoinGeckoPlan.Analyst);
    }

    public Task<OnchainTopTraders> GetTopTradersAsync(string networkId, string tokenAddress, OnchainTopTradersOptions? options = null, CancellationToken ct = default)
    {
        var path = UriTemplateExpander.Expand("onchain/networks/{networkId}/tokens/{tokenAddress}/top_traders", [("networkId", networkId), ("tokenAddress", tokenAddress)]);
        var qs = new QueryStringBuilder()
            .Add("traders", options?.Traders)
            .Add("sort", options?.Sort)
            .AddFlag("include_address_label", options?.IncludeAddressLabel);
        return _http.GetDataAsync(path + qs, CoinGeckoJsonContext.Default.JsonApiResponseOnchainTopTraders, ct, CoinGeckoPlan.Analyst);
    }

    public Task<OnchainTopHolders> GetTopHoldersAsync(string network, string address, OnchainTopHoldersOptions? options = null, CancellationToken ct = default)
    {
        var path = UriTemplateExpander.Expand("onchain/networks/{network}/tokens/{address}/top_holders", [("network", network), ("address", address)]);
        var qs = new QueryStringBuilder()
            .Add("holders", options?.Holders)
            .Add("include_pnl_details", options?.IncludePnlDetails);
        return _http.GetDataAsync(path + qs, CoinGeckoJsonContext.Default.JsonApiResponseOnchainTopHolders, ct, CoinGeckoPlan.Analyst);
    }

    public Task<OnchainHoldersChart> GetHoldersChartAsync(string network, string tokenAddress, MarketChartRange days, CancellationToken ct = default)
    {
        var path = UriTemplateExpander.Expand("onchain/networks/{network}/tokens/{tokenAddress}/holders_chart", [("network", network), ("tokenAddress", tokenAddress)]);
        var qs = new QueryStringBuilder()
            .AddEnum("days", days);
        return _http.GetDataAsync(path + qs, CoinGeckoJsonContext.Default.JsonApiResponseOnchainHoldersChart, ct, CoinGeckoPlan.Analyst);
    }

    public Task<OnchainCategory[]> GetCategoriesAsync(OnchainCategoriesOptions? options = null, CancellationToken ct = default)
    {
        var qs = new QueryStringBuilder()
            .Add("page", options?.Page)
            .Add("sort", options?.Sort);
        return _http.GetDataAsync("onchain/categories" + qs, CoinGeckoJsonContext.Default.JsonApiResponseOnchainCategoryArray, ct, CoinGeckoPlan.Analyst);
    }

    public Task<Pool[]> GetCategoryPoolsAsync(string categoryId, OnchainPoolsListOptions? options = null, CancellationToken ct = default)
    {
        var path = UriTemplateExpander.Expand("onchain/categories/{categoryId}/pools", [("categoryId", categoryId)]);
        var qs = new QueryStringBuilder()
            .AddList("include", options?.Include)
            .Add("page", options?.Page)
            .Add("sort", options?.Sort);
        return _http.GetDataAsync(path + qs, CoinGeckoJsonContext.Default.JsonApiResponsePoolArray, ct, CoinGeckoPlan.Analyst);
    }

    public Task<WalletBalances> GetWalletBalancesAsync(string address, IReadOnlyList<string> networks, WalletBalancesOptions? options = null, CancellationToken ct = default)
    {
        var path = UriTemplateExpander.Expand("onchain/wallets/{address}/balances", [("address", address)]);
        var qs = new QueryStringBuilder()
            .AddList("networks", networks)
            .Add("sort", options?.Sort)
            .Add("token_type", options?.TokenType)
            .Add("value_usd_min", options?.ValueUsdMin)
            .Add("reserve_in_usd_min", options?.ReserveInUsdMin)
            .Add("page", options?.Page)
            .Add("per_page", options?.PerPage);
        return _http.GetDataAsync(path + qs, CoinGeckoJsonContext.Default.JsonApiResponseWalletBalances, ct, CoinGeckoPlan.Analyst);
    }

    public Task<WalletPnl> GetWalletPnlAsync(string address, IReadOnlyList<string> networks, WalletPnlOptions? options = null, CancellationToken ct = default)
    {
        var path = UriTemplateExpander.Expand("onchain/wallets/{address}/pnl", [("address", address)]);
        var qs = new QueryStringBuilder()
            .AddList("networks", networks)
            .Add("sort", options?.Sort)
            .Add("page", options?.Page)
            .Add("per_page", options?.PerPage);
        return _http.GetDataAsync(path + qs, CoinGeckoJsonContext.Default.JsonApiResponseWalletPnl, ct, CoinGeckoPlan.Analyst);
    }

    public Task<WalletPnlChart> GetWalletPnlChartAsync(string address, IReadOnlyList<string> networks, int? days = null, string? interval = null, CancellationToken ct = default)
    {
        var path = UriTemplateExpander.Expand("onchain/wallets/{address}/pnl_chart", [("address", address)]);
        var qs = new QueryStringBuilder()
            .AddList("networks", networks)
            .Add("days", days)
            .Add("interval", interval);
        return _http.GetDataAsync(path + qs, CoinGeckoJsonContext.Default.JsonApiResponseWalletPnlChart, ct, CoinGeckoPlan.Analyst);
    }

    public Task<CursorPage<WalletTransfer>> GetWalletTransfersAsync(string network, string address, WalletTransfersOptions? options = null, CancellationToken ct = default)
    {
        var path = UriTemplateExpander.Expand("onchain/networks/{network}/wallets/{address}/transfers", [("network", network), ("address", address)]);
        var qs = new QueryStringBuilder()
            .Add("token", options?.Token)
            .AddUnixSeconds("from", options?.From)
            .AddUnixSeconds("to", options?.To)
            .Add("direction", options?.Direction)
            .Add("cursor", options?.Cursor)
            .Add("per_page", options?.PerPage);
        return _http.GetCursorPageAsync(path + qs, CoinGeckoJsonContext.Default.JsonApiResponseWalletTransferArray, ct, CoinGeckoPlan.Analyst);
    }

    public Task<CursorPage<OnchainTrade>> GetWalletTradesAsync(string network, string address, WalletTradesOptions? options = null, CancellationToken ct = default)
    {
        var path = UriTemplateExpander.Expand("onchain/networks/{network}/wallets/{address}/trades", [("network", network), ("address", address)]);
        var qs = new QueryStringBuilder()
            .Add("token", options?.Token)
            .AddUnixSeconds("from", options?.From)
            .AddUnixSeconds("to", options?.To)
            .AddFlag("include_anomalous", options?.IncludeAnomalous)
            .Add("cursor", options?.Cursor)
            .Add("per_page", options?.PerPage);
        return _http.GetCursorPageAsync(path + qs, CoinGeckoJsonContext.Default.JsonApiResponseOnchainTradeArray, ct, CoinGeckoPlan.Analyst);
    }

    public IAsyncEnumerable<OnchainTrade> EnumeratePoolTradesAsync(string network, string poolAddress, OnchainTradesOptions? options = null, CancellationToken ct = default)
    {
        var baseOptions = options ?? new OnchainTradesOptions();
        return PaginationHelper.EnumerateCursorAsync(
            (cursor, c) => GetPoolTradesAsync(network, poolAddress, baseOptions with { Cursor = cursor }, c), baseOptions.Cursor, ct);
    }

    public IAsyncEnumerable<OnchainTrade> EnumeratePoolTradesRangeAsync(string network, string poolAddress, DateTimeOffset from, DateTimeOffset to, OnchainTradesOptions? options = null, CancellationToken ct = default)
    {
        var baseOptions = options ?? new OnchainTradesOptions();
        return PaginationHelper.EnumerateCursorAsync(
            (cursor, c) => GetPoolTradesRangeAsync(network, poolAddress, from, to, baseOptions with { Cursor = cursor }, c), baseOptions.Cursor, ct);
    }

    public IAsyncEnumerable<OnchainLiquidityEvent> EnumeratePoolLiquidityEventsAsync(string network, string poolAddress, OnchainLiquidityEventsOptions? options = null, CancellationToken ct = default)
    {
        var baseOptions = options ?? new OnchainLiquidityEventsOptions();
        return PaginationHelper.EnumerateCursorAsync(
            (cursor, c) => GetPoolLiquidityEventsAsync(network, poolAddress, baseOptions with { Cursor = cursor }, c), baseOptions.Cursor, ct);
    }

    public IAsyncEnumerable<OnchainTrade> EnumerateTokenTradesAsync(string network, string tokenAddress, OnchainTradesOptions? options = null, CancellationToken ct = default)
    {
        var baseOptions = options ?? new OnchainTradesOptions();
        return PaginationHelper.EnumerateCursorAsync(
            (cursor, c) => GetTokenTradesAsync(network, tokenAddress, baseOptions with { Cursor = cursor }, c), baseOptions.Cursor, ct);
    }

    public IAsyncEnumerable<OnchainTrade> EnumerateTokenTradesRangeAsync(string network, string tokenAddress, DateTimeOffset from, DateTimeOffset to, OnchainTradesOptions? options = null, CancellationToken ct = default)
    {
        var baseOptions = options ?? new OnchainTradesOptions();
        return PaginationHelper.EnumerateCursorAsync(
            (cursor, c) => GetTokenTradesRangeAsync(network, tokenAddress, from, to, baseOptions with { Cursor = cursor }, c), baseOptions.Cursor, ct);
    }

    public IAsyncEnumerable<WalletTransfer> EnumerateWalletTransfersAsync(string network, string address, WalletTransfersOptions? options = null, CancellationToken ct = default)
    {
        var baseOptions = options ?? new WalletTransfersOptions();
        return PaginationHelper.EnumerateCursorAsync(
            (cursor, c) => GetWalletTransfersAsync(network, address, baseOptions with { Cursor = cursor }, c), baseOptions.Cursor, ct);
    }

    public IAsyncEnumerable<OnchainTrade> EnumerateWalletTradesAsync(string network, string address, WalletTradesOptions? options = null, CancellationToken ct = default)
    {
        var baseOptions = options ?? new WalletTradesOptions();
        return PaginationHelper.EnumerateCursorAsync(
            (cursor, c) => GetWalletTradesAsync(network, address, baseOptions with { Cursor = cursor }, c), baseOptions.Cursor, ct);
    }

    public IAsyncEnumerable<Pool> EnumerateTrendingPoolsAsync(
        OnchainTrendingPoolsOptions? options = null, CancellationToken ct = default)
    {
        var baseOptions = options ?? new OnchainTrendingPoolsOptions();
        // GeckoTerminal returns 20 pools per page (fixed).
        return PaginationHelper.EnumerateAsync<Pool>(
            fetchPage: async (page, c) =>
                (IReadOnlyList<Pool>)await GetTrendingPoolsAsync(baseOptions with { Page = page }, c).ConfigureAwait(false),
            perPage: 20,
            ct: ct);
    }

    public IAsyncEnumerable<Pool> EnumerateTopPoolsByNetworkAsync(
        string network, OnchainPoolsListOptions? options = null, CancellationToken ct = default)
    {
        var baseOptions = options ?? new OnchainPoolsListOptions();
        // GeckoTerminal returns 20 pools per page (fixed).
        return PaginationHelper.EnumerateAsync<Pool>(
            fetchPage: async (page, c) =>
                (IReadOnlyList<Pool>)await GetTopPoolsByNetworkAsync(network, baseOptions with { Page = page }, c).ConfigureAwait(false),
            perPage: 20,
            ct: ct);
    }

    public IAsyncEnumerable<Pool> EnumerateNewPoolsAsync(
        OnchainPoolsListOptions? options = null, CancellationToken ct = default)
    {
        var baseOptions = options ?? new OnchainPoolsListOptions();
        // GeckoTerminal returns 20 pools per page (fixed).
        return PaginationHelper.EnumerateAsync<Pool>(
            fetchPage: async (page, c) =>
                (IReadOnlyList<Pool>)await GetNewPoolsAsync(baseOptions with { Page = page }, c).ConfigureAwait(false),
            perPage: 20,
            ct: ct);
    }

    private async Task<IReadOnlyList<OnchainOhlcv>> GetOhlcvAsync(string uri, CancellationToken ct, CoinGeckoPlan? requiredPlan = null)
    {
        var resource = await _http.GetDataAsync(uri, CoinGeckoJsonContext.Default.JsonApiResponseOnchainOhlcvResource, ct, requiredPlan).ConfigureAwait(false);
        return (resource.Attributes?.OhlcvList ?? [])
            .Where(static row => row.Length >= 6)
            .Select(static row => new OnchainOhlcv(
                DateTimeOffset.FromUnixTimeSeconds((long)row[0]), row[1], row[2], row[3], row[4], row[5]))
            .ToArray();
    }
}
