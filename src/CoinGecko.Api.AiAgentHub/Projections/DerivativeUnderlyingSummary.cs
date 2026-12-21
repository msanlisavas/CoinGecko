namespace CoinGecko.Api.AiAgentHub.Projections;

/// <summary>Compact derivatives overview of one underlying asset.</summary>
/// <param name="Id">Coin id or RWA id.</param>
/// <param name="Symbol">Asset symbol.</param>
/// <param name="Name">Asset name.</param>
/// <param name="PriceUsd">Current price.</param>
/// <param name="Change24hPercent">24h price change.</param>
/// <param name="OpenInterestUsd">Open interest across exchanges.</param>
/// <param name="OpenInterestChange24hPercent">24h change in open interest.</param>
/// <param name="FundingRate">Funding rate.</param>
/// <param name="Volume24hUsd">Derivatives volume.</param>
public sealed record DerivativeUnderlyingSummary(
    string Id,
    string Symbol,
    string Name,
    decimal? PriceUsd,
    decimal? Change24hPercent,
    decimal? OpenInterestUsd,
    decimal? OpenInterestChange24hPercent,
    decimal? FundingRate,
    decimal? Volume24hUsd);
