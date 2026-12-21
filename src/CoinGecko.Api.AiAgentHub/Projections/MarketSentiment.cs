namespace CoinGecko.Api.AiAgentHub.Projections;

/// <summary>Current Crypto Fear &amp; Greed reading with overall market moves.</summary>
/// <param name="FearAndGreedIndex">0 (extreme fear) to 100 (extreme greed).</param>
/// <param name="Sentiment">Label for the index value.</param>
/// <param name="MarketCapChange24hPercent">24h change of the total crypto market cap.</param>
/// <param name="VolumeChange24hPercent">24h change of the total crypto volume.</param>
public sealed record MarketSentiment(
    int? FearAndGreedIndex,
    string? Sentiment,
    decimal? MarketCapChange24hPercent,
    decimal? VolumeChange24hPercent);
