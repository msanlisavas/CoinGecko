namespace CoinGecko.Api.AiAgentHub.Projections;

/// <summary>Compact coin insight for LLM consumption.</summary>
/// <param name="Title">Insight title.</param>
/// <param name="Description">Insight text.</param>
/// <param name="PostedAt">When it was published.</param>
/// <param name="RelatedCoinIds">Coins the insight is about.</param>
public sealed record InsightSummary(
    string Title,
    string Description,
    DateTimeOffset? PostedAt,
    IReadOnlyList<string>? RelatedCoinIds);
