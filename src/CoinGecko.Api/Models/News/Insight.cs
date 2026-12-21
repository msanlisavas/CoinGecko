using System.Text.Json.Serialization;

namespace CoinGecko.Api.Models.News;

/// <summary>An AI-generated coin insight published by CoinGecko.</summary>
public sealed class Insight
{
    /// <summary>Insight title.</summary>
    [JsonPropertyName("title")] public string? Title { get; init; }

    /// <summary>Insight description.</summary>
    [JsonPropertyName("description")] public string? Description { get; init; }

    /// <summary>Related coin IDs.</summary>
    [JsonPropertyName("related_coin_ids")] public IReadOnlyList<string>? RelatedCoinIds { get; init; }

    /// <summary>Insight posted timestamp in ISO 8601 format.</summary>
    [JsonPropertyName("posted_at")] public DateTimeOffset? PostedAt { get; init; }
}

/// <summary>Query options for <c>/insights</c>.</summary>
public sealed record InsightsOptions
{
    /// <summary>Page number (1–20).</summary>
    public int? Page { get; init; }

    /// <summary>Results per page (1–20). Upstream default: 10.</summary>
    public int? PerPage { get; init; }

    /// <summary>Only return insights about this coin.</summary>
    public string? CoinId { get; init; }

    /// <summary>Start date (inclusive).</summary>
    public DateOnly? From { get; init; }

    /// <summary>End date (inclusive).</summary>
    public DateOnly? To { get; init; }
}
