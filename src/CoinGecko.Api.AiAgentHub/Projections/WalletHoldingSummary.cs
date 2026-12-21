namespace CoinGecko.Api.AiAgentHub.Projections;

/// <summary>Compact wallet token balance for LLM consumption.</summary>
/// <param name="Network">Network id.</param>
/// <param name="TokenAddress">Token contract address; <c>null</c> for native tokens.</param>
/// <param name="Symbol">Token symbol.</param>
/// <param name="Name">Token name.</param>
/// <param name="Balance">Token balance.</param>
/// <param name="ValueUsd">Value in USD.</param>
/// <param name="Change24hPercent">24h price change of the token.</param>
public sealed record WalletHoldingSummary(
    string Network,
    string? TokenAddress,
    string Symbol,
    string Name,
    decimal? Balance,
    decimal? ValueUsd,
    decimal? Change24hPercent);
