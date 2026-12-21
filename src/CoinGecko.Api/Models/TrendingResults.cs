using System.Text.Json.Serialization;

namespace CoinGecko.Api.Models;

/// <summary>Response from <c>GET /search/trending</c>.</summary>
public sealed class TrendingResults
{
    /// <summary>Trending coins (up to 15 on Demo / 30 on Analyst+).</summary>
    [JsonPropertyName("coins")] public IReadOnlyList<TrendingCoinItem> Coins { get; init; } = Array.Empty<TrendingCoinItem>();

    /// <summary>Trending NFT collections.</summary>
    [JsonPropertyName("nfts")] public IReadOnlyList<TrendingNftItem> Nfts { get; init; } = Array.Empty<TrendingNftItem>();

    /// <summary>Trending categories.</summary>
    [JsonPropertyName("categories")] public IReadOnlyList<TrendingCategoryItem> Categories { get; init; } = Array.Empty<TrendingCategoryItem>();
}

/// <summary>A trending coin row.</summary>
public sealed class TrendingCoinItem
{
    /// <summary>Inner <c>item</c> object with the coin metadata.</summary>
    [JsonPropertyName("item")] public TrendingCoinData? Item { get; init; }
}

/// <summary>Coin metadata inside a trending row.</summary>
public sealed class TrendingCoinData
{
    /// <summary>Coin id (e.g. <c>"bitcoin"</c>).</summary>
    [JsonPropertyName("id")] public string? Id { get; init; }

    /// <summary>CoinGecko numeric rank id.</summary>
    [JsonPropertyName("coin_id")] public long? CoinId { get; init; }

    /// <summary>Display name.</summary>
    [JsonPropertyName("name")] public string? Name { get; init; }

    /// <summary>Ticker symbol.</summary>
    [JsonPropertyName("symbol")] public string? Symbol { get; init; }

    /// <summary>Market-cap rank at the time of the snapshot.</summary>
    [JsonPropertyName("market_cap_rank")] public int? MarketCapRank { get; init; }

    /// <summary>Small icon URL.</summary>
    [JsonPropertyName("thumb")] public string? Thumb { get; init; }

    /// <summary>Large icon URL.</summary>
    [JsonPropertyName("large")] public string? Large { get; init; }

    /// <summary>Relative trending score (0 = top).</summary>
    [JsonPropertyName("score")] public int? Score { get; init; }

    /// <summary>Coin small image URL.</summary>
    [JsonPropertyName("small")] public string? Small { get; init; }

    /// <summary>Coin web slug.</summary>
    [JsonPropertyName("slug")] public string? Slug { get; init; }

    /// <summary>Coin price in BTC.</summary>
    [JsonPropertyName("price_btc")] public decimal? PriceBtc { get; init; }

    /// <summary>Data.</summary>
    [JsonPropertyName("data")] public TrendingCoinMarketData? Data { get; init; }
}

/// <summary>A trending NFT collection row.</summary>
public sealed class TrendingNftItem
{
    /// <summary>NFT id.</summary>
    [JsonPropertyName("id")] public string? Id { get; init; }

    /// <summary>Display name.</summary>
    [JsonPropertyName("name")] public string? Name { get; init; }

    /// <summary>Ticker symbol.</summary>
    [JsonPropertyName("symbol")] public string? Symbol { get; init; }

    /// <summary>Small icon URL.</summary>
    [JsonPropertyName("thumb")] public string? Thumb { get; init; }

    /// <summary>24-hour floor price change in native currency.</summary>
    [JsonPropertyName("floor_price_24h_percentage_change")] public decimal? FloorPrice24hPercentageChange { get; init; }

    /// <summary>NFT contract internal ID.</summary>
    [JsonPropertyName("nft_contract_id")] public long? NftContractId { get; init; }

    /// <summary>NFT collection native currency symbol.</summary>
    [JsonPropertyName("native_currency_symbol")] public string? NativeCurrencySymbol { get; init; }

    /// <summary>NFT collection floor price in native currency.</summary>
    [JsonPropertyName("floor_price_in_native_currency")] public decimal? FloorPriceInNativeCurrency { get; init; }

    /// <summary>Data.</summary>
    [JsonPropertyName("data")] public TrendingNftMarketData? Data { get; init; }
}

/// <summary>A trending category row.</summary>
public sealed class TrendingCategoryItem
{
    /// <summary>Category id.</summary>
    [JsonPropertyName("id")] public long? Id { get; init; }

    /// <summary>Display name.</summary>
    [JsonPropertyName("name")] public string? Name { get; init; }

    /// <summary>Market-cap change percentage (24h, USD).</summary>
    [JsonPropertyName("market_cap_1h_change")] public decimal? MarketCap1hChange { get; init; }

    /// <summary>Top 3 coins image URLs in the category.</summary>
    [JsonPropertyName("top_3_coins_images")] public IReadOnlyList<string>? Top3CoinsImages { get; init; }

    /// <summary>Category web slug.</summary>
    [JsonPropertyName("slug")] public string? Slug { get; init; }

    /// <summary>Number of coins in the category.</summary>
    [JsonPropertyName("coins_count")] public string? CoinsCount { get; init; }

    /// <summary>Data.</summary>
    [JsonPropertyName("data")] public TrendingCategoryMarketData? Data { get; init; }
}

/// <summary>Market data attached to a trending coin.</summary>
public sealed class TrendingCoinMarketData
{
    /// <summary>Coin price in USD.</summary>
    [JsonPropertyName("price")] public decimal? Price { get; init; }

    /// <summary>Coin price in BTC.</summary>
    [JsonPropertyName("price_btc")] public string? PriceBtc { get; init; }

    /// <summary>Coin price change percentage in 24 hours by currency.</summary>
    [JsonPropertyName("price_change_percentage_24h")] public IReadOnlyDictionary<string, decimal?>? PriceChangePercentage24h { get; init; }

    /// <summary>Coin market cap in USD.</summary>
    [JsonPropertyName("market_cap")] public string? MarketCap { get; init; }

    /// <summary>Coin market cap in BTC.</summary>
    [JsonPropertyName("market_cap_btc")] public string? MarketCapBtc { get; init; }

    /// <summary>Coin total volume in USD.</summary>
    [JsonPropertyName("total_volume")] public string? TotalVolume { get; init; }

    /// <summary>Coin total volume in BTC.</summary>
    [JsonPropertyName("total_volume_btc")] public string? TotalVolumeBtc { get; init; }

    /// <summary>Coin sparkline image URL.</summary>
    [JsonPropertyName("sparkline")] public string? Sparkline { get; init; }

    /// <summary>Content.</summary>
    [JsonPropertyName("content")] public TrendingContent? Content { get; init; }
}

/// <summary>Market data attached to a trending NFT collection.</summary>
public sealed class TrendingNftMarketData
{
    /// <summary>NFT collection floor price.</summary>
    [JsonPropertyName("floor_price")] public string? FloorPrice { get; init; }

    /// <summary>NFT collection floor price in USD 24 hours percentage change.</summary>
    [JsonPropertyName("floor_price_in_usd_24h_percentage_change")] public string? FloorPriceInUsd24hPercentageChange { get; init; }

    /// <summary>NFT collection volume in 24 hours.</summary>
    [JsonPropertyName("h24_volume")] public string? H24Volume { get; init; }

    /// <summary>NFT collection 24 hours average sale price.</summary>
    [JsonPropertyName("h24_average_sale_price")] public string? H24AverageSalePrice { get; init; }

    /// <summary>NFT collection sparkline image URL.</summary>
    [JsonPropertyName("sparkline")] public string? Sparkline { get; init; }

    /// <summary>Content.</summary>
    [JsonPropertyName("content")] public TrendingContent? Content { get; init; }
}

/// <summary>Market data attached to a trending category.</summary>
public sealed class TrendingCategoryMarketData
{
    /// <summary>Category market cap.</summary>
    [JsonPropertyName("market_cap")] public decimal? MarketCap { get; init; }

    /// <summary>Category market cap in BTC.</summary>
    [JsonPropertyName("market_cap_btc")] public decimal? MarketCapBtc { get; init; }

    /// <summary>Category total volume.</summary>
    [JsonPropertyName("total_volume")] public decimal? TotalVolume { get; init; }

    /// <summary>Category total volume in BTC.</summary>
    [JsonPropertyName("total_volume_btc")] public decimal? TotalVolumeBtc { get; init; }

    /// <summary>Category market cap change percentage in 24 hours by currency.</summary>
    [JsonPropertyName("market_cap_change_percentage_24h")] public IReadOnlyDictionary<string, decimal?>? MarketCapChangePercentage24h { get; init; }

    /// <summary>Category sparkline image URL.</summary>
    [JsonPropertyName("sparkline")] public string? Sparkline { get; init; }
}

/// <summary>Editorial content attached to a trending item.</summary>
public sealed class TrendingContent
{
    /// <summary>Title.</summary>
    [JsonPropertyName("title")] public string? Title { get; init; }

    /// <summary>Description.</summary>
    [JsonPropertyName("description")] public string? Description { get; init; }
}
