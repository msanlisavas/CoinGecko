namespace CoinGecko.Api.AiAgentHub.Projections;

/// <summary>Wallet holdings for LLM consumption.</summary>
/// <param name="Address">Wallet address.</param>
/// <param name="TotalValueUsd">Total value in USD.</param>
/// <param name="Holdings">Largest holdings first.</param>
public sealed record WalletBalanceSummary(
    string Address,
    decimal? TotalValueUsd,
    IReadOnlyList<WalletHoldingSummary> Holdings);
