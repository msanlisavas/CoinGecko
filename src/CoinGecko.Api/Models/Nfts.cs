using System.Text.Json.Serialization;

namespace CoinGecko.Api.Models;

/// <summary>NFT collection id-map entry.</summary>
public sealed class NftListItem
{
    /// <summary>NFT id.</summary>
    [JsonPropertyName("id")] public string? Id { get; init; }
    /// <summary>Contract address (for EVM chains).</summary>
    [JsonPropertyName("contract_address")] public string? ContractAddress { get; init; }
    /// <summary>Display name.</summary>
    [JsonPropertyName("name")] public string? Name { get; init; }
    /// <summary>Asset platform id.</summary>
    [JsonPropertyName("asset_platform_id")] public string? AssetPlatformId { get; init; }
    /// <summary>Ticker symbol (not always set for NFTs).</summary>
    [JsonPropertyName("symbol")] public string? Symbol { get; init; }
}

/// <summary>Full NFT collection detail.</summary>
public class Nft
{
    /// <summary>NFT id.</summary>
    [JsonPropertyName("id")] public string? Id { get; init; }
    /// <summary>Contract address.</summary>
    [JsonPropertyName("contract_address")] public string? ContractAddress { get; init; }
    /// <summary>Asset platform id.</summary>
    [JsonPropertyName("asset_platform_id")] public string? AssetPlatformId { get; init; }
    /// <summary>Display name.</summary>
    [JsonPropertyName("name")] public string? Name { get; init; }
    /// <summary>Ticker symbol.</summary>
    [JsonPropertyName("symbol")] public string? Symbol { get; init; }
    /// <summary>HTML description.</summary>
    [JsonPropertyName("description")] public string? Description { get; init; }
    /// <summary>Native currency (e.g. <c>"eth"</c>).</summary>
    [JsonPropertyName("native_currency")] public string? NativeCurrency { get; init; }
    /// <summary>Native currency symbol (e.g. <c>"ETH"</c>).</summary>
    [JsonPropertyName("native_currency_symbol")] public string? NativeCurrencySymbol { get; init; }
    /// <summary>Floor price in native currency + USD.</summary>
    [JsonPropertyName("floor_price")] public IReadOnlyDictionary<string, decimal?>? FloorPrice { get; init; }
    /// <summary>Market capitalization (native + USD).</summary>
    [JsonPropertyName("market_cap")] public IReadOnlyDictionary<string, decimal?>? MarketCap { get; init; }
    /// <summary>24h trading volume (native + USD).</summary>
    [JsonPropertyName("volume_24h")] public IReadOnlyDictionary<string, decimal?>? Volume24h { get; init; }
    /// <summary>Floor-price 24h change percentage (native).</summary>
    [JsonPropertyName("floor_price_24h_percentage_change")] public IReadOnlyDictionary<string, decimal?>? FloorPrice24hPercentageChange { get; init; }
    /// <summary>Total supply.</summary>
    [JsonPropertyName("total_supply")] public decimal? TotalSupply { get; init; }
    /// <summary>Holders count.</summary>
    [JsonPropertyName("number_of_unique_addresses")] public decimal? NumberOfUniqueAddresses { get; init; }
    /// <summary>24h change in holder count.</summary>
    [JsonPropertyName("number_of_unique_addresses_24h_percentage_change")] public decimal? NumberOfUniqueAddresses24hPercentageChange { get; init; }
    /// <summary>Image set.</summary>
    [JsonPropertyName("image")] public NftImage? Image { get; init; }
    /// <summary>Banner image URL.</summary>
    [JsonPropertyName("banner_image")] public string? BannerImage { get; init; }
    /// <summary>Links to external sites.</summary>
    [JsonPropertyName("links")] public NftLinks? Links { get; init; }
    /// <summary>NFT collection web slug.</summary>
    [JsonPropertyName("web_slug")] public string? WebSlug { get; init; }
    /// <summary>NFT collection market cap rank.</summary>
    [JsonPropertyName("market_cap_rank")] public int? MarketCapRank { get; init; }
    /// <summary>NFT collection floor price in USD 24 hours percentage change.</summary>
    [JsonPropertyName("floor_price_in_usd_24h_percentage_change")] public decimal? FloorPriceInUsd24hPercentageChange { get; init; }
    /// <summary>NFT collection market cap 24 hours percentage change.</summary>
    [JsonPropertyName("market_cap_24h_percentage_change")] public IReadOnlyDictionary<string, decimal?>? MarketCap24hPercentageChange { get; init; }
    /// <summary>NFT collection volume in 24 hours percentage change.</summary>
    [JsonPropertyName("volume_24h_percentage_change")] public IReadOnlyDictionary<string, decimal?>? Volume24hPercentageChange { get; init; }
    /// <summary>NFT collection volume in USD 24 hours percentage change.</summary>
    [JsonPropertyName("volume_in_usd_24h_percentage_change")] public decimal? VolumeInUsd24hPercentageChange { get; init; }
    /// <summary>NFT collection one day sales.</summary>
    [JsonPropertyName("one_day_sales")] public decimal? OneDaySales { get; init; }
    /// <summary>NFT collection one day sales 24 hours percentage change.</summary>
    [JsonPropertyName("one_day_sales_24h_percentage_change")] public decimal? OneDaySales24hPercentageChange { get; init; }
    /// <summary>NFT collection one day average sale price.</summary>
    [JsonPropertyName("one_day_average_sale_price")] public decimal? OneDayAverageSalePrice { get; init; }
    /// <summary>NFT collection one day average sale price 24 hours percentage change.</summary>
    [JsonPropertyName("one_day_average_sale_price_24h_percentage_change")] public decimal? OneDayAverageSalePrice24hPercentageChange { get; init; }
    /// <summary>NFT collection floor price 7 days percentage change.</summary>
    [JsonPropertyName("floor_price_7d_percentage_change")] public IReadOnlyDictionary<string, decimal?>? FloorPrice7dPercentageChange { get; init; }
    /// <summary>NFT collection floor price 14 days percentage change.</summary>
    [JsonPropertyName("floor_price_14d_percentage_change")] public IReadOnlyDictionary<string, decimal?>? FloorPrice14dPercentageChange { get; init; }
    /// <summary>NFT collection floor price 30 days percentage change.</summary>
    [JsonPropertyName("floor_price_30d_percentage_change")] public IReadOnlyDictionary<string, decimal?>? FloorPrice30dPercentageChange { get; init; }
    /// <summary>NFT collection floor price 60 days percentage change.</summary>
    [JsonPropertyName("floor_price_60d_percentage_change")] public IReadOnlyDictionary<string, decimal?>? FloorPrice60dPercentageChange { get; init; }
    /// <summary>NFT collection floor price 1 year percentage change.</summary>
    [JsonPropertyName("floor_price_1y_percentage_change")] public IReadOnlyDictionary<string, decimal?>? FloorPrice1yPercentageChange { get; init; }
    /// <summary>NFT collection block explorer links.</summary>
    [JsonPropertyName("explorers")] public IReadOnlyList<NftExplorer>? Explorers { get; init; }
    /// <summary>NFT collection user favorites count.</summary>
    [JsonPropertyName("user_favorites_count")] public long? UserFavoritesCount { get; init; }
    /// <summary>NFT collection all time highs.</summary>
    [JsonPropertyName("ath")] public IReadOnlyDictionary<string, decimal?>? Ath { get; init; }
    /// <summary>NFT collection all time highs change percentage.</summary>
    [JsonPropertyName("ath_change_percentage")] public IReadOnlyDictionary<string, decimal?>? AthChangePercentage { get; init; }
    /// <summary>NFT collection all time highs date.</summary>
    [JsonPropertyName("ath_date")] public IReadOnlyDictionary<string, string?>? AthDate { get; init; }
}

/// <summary>NFT paged-markets row.</summary>
public sealed class NftMarket : Nft
{
    /// <summary>UNIX seconds since last update.</summary>
    [JsonPropertyName("last_updated_at")] public string? LastUpdatedAt { get; init; }
}

/// <summary>NFT image variants.</summary>
public sealed class NftImage
{
    /// <summary>Small size.</summary>
    [JsonPropertyName("small")] public string? Small { get; init; }
    /// <summary>Small 2x size.</summary>
    [JsonPropertyName("small_2x")] public string? Small2x { get; init; }
}

/// <summary>NFT external links.</summary>
public sealed class NftLinks
{
    /// <summary>Home URL.</summary>
    [JsonPropertyName("homepage")] public string? Homepage { get; init; }
    /// <summary>Twitter URL.</summary>
    [JsonPropertyName("twitter")] public string? Twitter { get; init; }
    /// <summary>Discord URL.</summary>
    [JsonPropertyName("discord")] public string? Discord { get; init; }
}

/// <summary>One NFT marketplace listing.</summary>
public sealed class NftTicker
{
    /// <summary>Floor price in ETH.</summary>
    [JsonPropertyName("floor_price_in_native_currency")] public decimal? FloorPriceInNativeCurrency { get; init; }
    /// <summary>Native currency code.</summary>
    [JsonPropertyName("native_currency")] public string? NativeCurrency { get; init; }
    /// <summary>Last updated ISO-8601.</summary>
    [JsonPropertyName("updated_at")] public string? UpdatedAt { get; init; }
    /// <summary>NFT marketplace.</summary>
    [JsonPropertyName("nft_marketplace_id")] public string? NftMarketplaceId { get; init; }
    /// <summary>Marketplace name.</summary>
    [JsonPropertyName("name")] public string? Name { get; init; }
    /// <summary>Marketplace home URL.</summary>
    [JsonPropertyName("nft_collection_url")] public string? NftCollectionUrl { get; init; }
    /// <summary>NFT collection volume in 24 hours in native currency.</summary>
    [JsonPropertyName("h24_volume_in_native_currency")] public decimal? H24VolumeInNativeCurrency { get; init; }
    /// <summary>NFT collection native currency symbol.</summary>
    [JsonPropertyName("native_currency_symbol")] public string? NativeCurrencySymbol { get; init; }
    /// <summary>NFT marketplace image URL.</summary>
    [JsonPropertyName("image")] public string? Image { get; init; }
}

/// <summary>Paged NFT-market options.</summary>
public sealed record NftMarketsOptions
{
    /// <summary>Filter to one chain.</summary>
    public string? AssetPlatformId { get; init; }
    /// <summary>Sort order.</summary>
    public string? Order { get; init; }
    /// <summary>Items per page.</summary>
    public int PerPage { get; init; } = 100;
    /// <summary>Page number.</summary>
    public int Page { get; init; } = 1;
}

/// <summary>NFT tickers wrapper.</summary>
public sealed class NftTickers
{
    /// <summary>Ticker list.</summary>
    [JsonPropertyName("tickers")] public IReadOnlyList<NftTicker> Tickers { get; init; } = Array.Empty<NftTicker>();
}

/// <summary>NFT market-chart point (timestamp + native-currency price).</summary>
public sealed record NftMarketChartPoint
{
    /// <summary>UTC timestamp.</summary>
    public DateTimeOffset Timestamp { get; init; }
    /// <summary>Floor price in native currency.</summary>
    public decimal? FloorPriceNative { get; init; }
    /// <summary>Floor price in USD.</summary>
    public decimal? FloorPriceUsd { get; init; }
    /// <summary>Market cap in native currency.</summary>
    public decimal? MarketCapNative { get; init; }
    /// <summary>24h volume in native currency.</summary>
    public decimal? Volume24hNative { get; init; }

    /// <summary>Market cap in USD at this timestamp.</summary>
    public decimal? MarketCapUsd { get; init; }

    /// <summary>24-hour volume in USD at this timestamp.</summary>
    public decimal? Volume24hUsd { get; init; }
}

/// <summary>A block explorer link for an NFT collection.</summary>
public sealed class NftExplorer
{
    /// <summary>Name.</summary>
    [JsonPropertyName("name")] public string? Name { get; init; }

    /// <summary>Link.</summary>
    [JsonPropertyName("link")] public string? Link { get; init; }
}
