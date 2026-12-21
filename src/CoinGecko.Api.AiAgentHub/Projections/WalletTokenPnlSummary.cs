namespace CoinGecko.Api.AiAgentHub.Projections;

/// <summary>Profit and loss of a wallet on one token.</summary>
/// <param name="Network">Network id.</param>
/// <param name="TokenAddress">Token contract address.</param>
/// <param name="Symbol">Token symbol.</param>
/// <param name="RealizedPnlUsd">Realized PnL.</param>
/// <param name="UnrealizedPnlUsd">Unrealized PnL.</param>
/// <param name="AverageBuyPriceUsd">Average buy price.</param>
/// <param name="AverageSellPriceUsd">Average sell price.</param>
public sealed record WalletTokenPnlSummary(
    string Network,
    string? TokenAddress,
    string Symbol,
    decimal? RealizedPnlUsd,
    decimal? UnrealizedPnlUsd,
    decimal? AverageBuyPriceUsd,
    decimal? AverageSellPriceUsd);
