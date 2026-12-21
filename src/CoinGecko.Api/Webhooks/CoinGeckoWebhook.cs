using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using CoinGecko.Api.Serialization;

namespace CoinGecko.Api.Webhooks;

/// <summary>Verifies and parses webhook deliveries from CoinGecko.</summary>
/// <remarks>
/// Verify against the raw request body, before any JSON parsing. Deliveries can be repeated, so
/// de-duplicate on the <see cref="EventIdHeader"/> value.
/// </remarks>
public static class CoinGeckoWebhook
{
    /// <summary>Header carrying the UNIX timestamp of the delivery.</summary>
    public const string TimestampHeader = "x-cg-timestamp";

    /// <summary>Header carrying the hex HMAC-SHA256 signature.</summary>
    public const string SignatureHeader = "x-cg-signature";

    /// <summary>Header carrying the unique event id.</summary>
    public const string EventIdHeader = "x-cg-event-id";

    /// <summary>Checks that a delivery was signed with your webhook secret. Runs in constant time with respect to the signature.</summary>
    /// <param name="secret">The full webhook secret, including its <c>whsec_</c> prefix.</param>
    /// <param name="timestamp">Value of <see cref="TimestampHeader"/>.</param>
    /// <param name="eventId">Value of <see cref="EventIdHeader"/>.</param>
    /// <param name="signature">Value of <see cref="SignatureHeader"/>.</param>
    /// <param name="body">Raw request body bytes.</param>
    /// <param name="tolerance">When set, also rejects deliveries whose timestamp is further than this from now.</param>
    /// <param name="timeProvider">Clock used with <paramref name="tolerance"/>; defaults to the system clock.</param>
    /// <returns><c>true</c> when the signature matches; <c>false</c> otherwise, including when a header is missing.</returns>
    public static bool VerifySignature(
        string secret,
        string? timestamp,
        string? eventId,
        string? signature,
        ReadOnlySpan<byte> body,
        TimeSpan? tolerance = null,
        TimeProvider? timeProvider = null)
    {
        ArgumentException.ThrowIfNullOrEmpty(secret);
        if (string.IsNullOrEmpty(timestamp) || string.IsNullOrEmpty(eventId) || string.IsNullOrEmpty(signature))
        {
            return false;
        }

        using var hmac = IncrementalHash.CreateHMAC(HashAlgorithmName.SHA256, Encoding.UTF8.GetBytes(secret));
        hmac.AppendData(Encoding.UTF8.GetBytes($"{timestamp}:{eventId}:"));
        hmac.AppendData(body);
        var expected = Encoding.ASCII.GetBytes(Convert.ToHexString(hmac.GetHashAndReset()));
        if (!CryptographicOperations.FixedTimeEquals(expected, Encoding.UTF8.GetBytes(signature.ToUpperInvariant())))
        {
            return false;
        }

        return tolerance is null || IsRecent(timestamp, tolerance.Value, timeProvider ?? TimeProvider.System);
    }

    /// <summary>Parses a delivery. Does not verify it: call <see cref="VerifySignature"/> first.</summary>
    /// <param name="body">Raw request body bytes.</param>
    /// <exception cref="JsonException">The body is not a CoinGecko webhook envelope.</exception>
    public static CoinGeckoWebhookEvent Parse(ReadOnlySpan<byte> body)
    {
        var context = CoinGeckoJsonContext.Default;
        var envelope = JsonSerializer.Deserialize(body, context.WebhookEnvelope);
        if (envelope?.EventType is not { } eventType)
        {
            throw new JsonException("Webhook body has no event_type.");
        }

        var data = envelope.Data;
        if (data.ValueKind != JsonValueKind.Object)
        {
            return new CoinGeckoWebhookEvent(eventType, null, data);
        }

        object? typed = eventType switch
        {
            CoinGeckoWebhookEventTypes.CoinInfoUpdated => data.Deserialize(context.CoinInfoUpdatedData),
            CoinGeckoWebhookEventTypes.CoinPriceMoved => data.Deserialize(context.CoinPriceMovedData),
            CoinGeckoWebhookEventTypes.CoinListed => data.Deserialize(context.CoinListedData),
            CoinGeckoWebhookEventTypes.CoinExchangeAdded => data.Deserialize(context.CoinExchangeAddedData),
            CoinGeckoWebhookEventTypes.InsightPublished => data.Deserialize(context.Insight),
            CoinGeckoWebhookEventTypes.NewsPublished => data.Deserialize(context.NewsArticle),
            _ => null,
        };
        return new CoinGeckoWebhookEvent(eventType, typed, data);
    }

    /// <summary>Verifies and parses a delivery in one step.</summary>
    /// <param name="secret">The full webhook secret, including its <c>whsec_</c> prefix.</param>
    /// <param name="timestamp">Value of <see cref="TimestampHeader"/>.</param>
    /// <param name="eventId">Value of <see cref="EventIdHeader"/>.</param>
    /// <param name="signature">Value of <see cref="SignatureHeader"/>.</param>
    /// <param name="body">Raw request body bytes.</param>
    /// <param name="webhookEvent">The parsed event when the method returns <c>true</c>.</param>
    /// <param name="tolerance">When set, also rejects deliveries whose timestamp is further than this from now.</param>
    /// <returns><c>false</c> when the signature does not match.</returns>
    /// <exception cref="JsonException">The signature matches but the body is not a CoinGecko webhook envelope.</exception>
    public static bool TryVerifyAndParse(
        string secret,
        string? timestamp,
        string? eventId,
        string? signature,
        ReadOnlySpan<byte> body,
        [NotNullWhen(true)] out CoinGeckoWebhookEvent? webhookEvent,
        TimeSpan? tolerance = null)
    {
        webhookEvent = VerifySignature(secret, timestamp, eventId, signature, body, tolerance) ? Parse(body) : null;
        return webhookEvent is not null;
    }

    private static bool IsRecent(string timestamp, TimeSpan tolerance, TimeProvider timeProvider)
    {
        if (!long.TryParse(timestamp, NumberStyles.None, CultureInfo.InvariantCulture, out var seconds))
        {
            return false;
        }

        var age = timeProvider.GetUtcNow().ToUnixTimeSeconds() - seconds;
        return Math.Abs((double)age) <= tolerance.TotalSeconds;
    }
}
