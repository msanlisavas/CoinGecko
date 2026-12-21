using System.Text.Json;

namespace CoinGecko.Api.Webhooks;

/// <summary>A webhook delivery sent by CoinGecko.</summary>
/// <remarks>
/// <see cref="Data"/> is one of <see cref="CoinInfoUpdatedData"/>, <see cref="CoinPriceMovedData"/>,
/// <see cref="CoinListedData"/>, <see cref="CoinExchangeAddedData"/>, <see cref="Models.News.Insight"/> or
/// <see cref="Models.News.NewsArticle"/>. It is <c>null</c> for event types this version does not know;
/// use <see cref="RawData"/> for those.
/// </remarks>
public sealed class CoinGeckoWebhookEvent
{
    internal CoinGeckoWebhookEvent(string eventType, object? data, JsonElement rawData)
    {
        EventType = eventType;
        Data = data;
        RawData = rawData;
    }

    /// <summary>Event type; see <see cref="CoinGeckoWebhookEventTypes"/>.</summary>
    public string EventType { get; }

    /// <summary>Typed payload, or <c>null</c> when the event type is unknown.</summary>
    public object? Data { get; }

    /// <summary>The payload exactly as it was received.</summary>
    public JsonElement RawData { get; }
}

/// <summary>Event types CoinGecko sends to webhooks.</summary>
public static class CoinGeckoWebhookEventTypes
{
    /// <summary>A coin's metadata changed. Payload: <see cref="CoinInfoUpdatedData"/>.</summary>
    public const string CoinInfoUpdated = "cg.coin.info.updated";

    /// <summary>A coin's price moved past the configured threshold. Payload: <see cref="CoinPriceMovedData"/>.</summary>
    public const string CoinPriceMoved = "cg.coin.price.moved";

    /// <summary>A new coin was listed. Payload: <see cref="CoinListedData"/>.</summary>
    public const string CoinListed = "cg.coin.listed";

    /// <summary>A coin was listed on another exchange. Payload: <see cref="CoinExchangeAddedData"/>.</summary>
    public const string CoinExchangeAdded = "cg.coin.exchange.added";

    /// <summary>A coin insight was published (Analyst+). Payload: <see cref="Models.News.Insight"/>.</summary>
    public const string InsightPublished = "cg.insight.published";

    /// <summary>A news article was published (Analyst+). Payload: <see cref="Models.News.NewsArticle"/>.</summary>
    public const string NewsPublished = "cg.news.published";
}
