namespace CoinGecko.Api.AiAgentHub.Projections;

/// <summary>Compact real-world asset row for LLM consumption.</summary>
/// <param name="Id">CoinGecko RWA id.</param>
/// <param name="Symbol">Asset symbol.</param>
/// <param name="Name">Asset name.</param>
/// <param name="AssetType">stock, commodity or etf.</param>
/// <param name="TokenizedPriceUsd">Price of the tokenized asset.</param>
/// <param name="Change24hPercent">24h price change.</param>
/// <param name="TokenizedMarketCapUsd">Market cap across tokenized versions.</param>
/// <param name="Volume24hUsd">24h volume across tokenized versions.</param>
public sealed record RwaSummary(
    string Id,
    string Symbol,
    string Name,
    string? AssetType,
    decimal? TokenizedPriceUsd,
    decimal? Change24hPercent,
    decimal? TokenizedMarketCapUsd,
    decimal? Volume24hUsd);
