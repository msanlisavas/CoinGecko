namespace CoinGecko.Api.AiAgentHub.Projections;

/// <summary>Compact public treasury holder for LLM consumption.</summary>
/// <param name="Name">Company or government.</param>
/// <param name="Symbol">Stock ticker, for companies.</param>
/// <param name="Country">Country code.</param>
/// <param name="Holdings">Units of the coin held.</param>
/// <param name="ValueUsd">Current value in USD.</param>
/// <param name="PercentOfSupply">Share of the total supply.</param>
public sealed record TreasuryHolderSummary(
    string Name,
    string? Symbol,
    string? Country,
    decimal? Holdings,
    decimal? ValueUsd,
    decimal? PercentOfSupply);
