namespace CoinGecko.Api.AiAgentHub.Projections;

/// <summary>Wallet profit and loss for LLM consumption.</summary>
/// <param name="Address">Wallet address.</param>
/// <param name="TotalRealizedPnlUsd">Realized PnL across tokens.</param>
/// <param name="TotalUnrealizedPnlUsd">Unrealized PnL across tokens.</param>
/// <param name="Tokens">Per-token breakdown.</param>
public sealed record WalletPnlSummary(
    string Address,
    decimal? TotalRealizedPnlUsd,
    decimal? TotalUnrealizedPnlUsd,
    IReadOnlyList<WalletTokenPnlSummary> Tokens);
