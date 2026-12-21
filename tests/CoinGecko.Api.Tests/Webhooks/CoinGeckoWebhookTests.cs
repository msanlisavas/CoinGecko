using System.Text;
using System.Text.Json;
using CoinGecko.Api.Models.News;
using CoinGecko.Api.Webhooks;

namespace CoinGecko.Api.Tests.Webhooks;

public class CoinGeckoWebhookTests
{
    private const string Secret = "whsec_test";
    private const string Timestamp = "1796616643";
    private const string EventId = "evt_1";

    // Computed independently with Python's hmac module.
    private const string Signature = "bca950de9ce569147a723e2c47e52fe0236747c394e890ad3134633a0e9b391a";

    private static readonly byte[] Body = Encoding.UTF8.GetBytes(
        """{"event_type":"cg.coin.price.moved","data":{"id":"bitcoin","symbol":"btc","name":"Bitcoin","current_price":81234.5,"price_change_percentage_24h":-5.2,"price_change_24h":-4456.1}}""");

    [Fact]
    public void Accepts_a_valid_signature_in_either_case()
    {
        CoinGeckoWebhook.VerifySignature(Secret, Timestamp, EventId, Signature, Body).ShouldBeTrue();
        CoinGeckoWebhook.VerifySignature(Secret, Timestamp, EventId, Signature.ToUpperInvariant(), Body).ShouldBeTrue();
    }

    [Theory]
    [InlineData("other", Timestamp, EventId, Signature)]
    [InlineData(Secret, "1796616644", EventId, Signature)]
    [InlineData(Secret, Timestamp, "evt_2", Signature)]
    [InlineData(Secret, Timestamp, EventId, "bca950")]
    [InlineData(Secret, Timestamp, EventId, "é")]
    [InlineData(Secret, null, EventId, Signature)]
    [InlineData(Secret, Timestamp, null, Signature)]
    [InlineData(Secret, Timestamp, EventId, null)]
    public void Rejects_anything_else(string secret, string? timestamp, string? eventId, string? signature)
        => CoinGeckoWebhook.VerifySignature(secret, timestamp, eventId, signature, Body).ShouldBeFalse();

    [Fact]
    public void Rejects_a_modified_body()
        => CoinGeckoWebhook.VerifySignature(Secret, Timestamp, EventId, Signature, [.. Body, (byte)' ']).ShouldBeFalse();

    [Theory]
    [InlineData(299, true)]
    [InlineData(301, false)]
    [InlineData(-301, false)]
    public void Tolerance_limits_the_age(int ageSeconds, bool expected)
    {
        var clock = new FixedClock(DateTimeOffset.FromUnixTimeSeconds(1796616643 + ageSeconds));
        CoinGeckoWebhook.VerifySignature(Secret, Timestamp, EventId, Signature, Body, TimeSpan.FromMinutes(5), clock).ShouldBe(expected);
    }

    [Fact]
    public void TryVerifyAndParse_returns_typed_data_only_when_the_signature_matches()
    {
        CoinGeckoWebhook.TryVerifyAndParse(Secret, Timestamp, EventId, Signature, Body, out var parsed).ShouldBeTrue();
        parsed.EventType.ShouldBe(CoinGeckoWebhookEventTypes.CoinPriceMoved);
        var data = parsed.Data.ShouldBeOfType<CoinPriceMovedData>();
        data.Id.ShouldBe("bitcoin");
        data.CurrentPrice.ShouldBe(81234.5m);
        data.PriceChangePercentage24h.ShouldBe(-5.2m);

        CoinGeckoWebhook.TryVerifyAndParse("other", Timestamp, EventId, Signature, Body, out var rejected).ShouldBeFalse();
        rejected.ShouldBeNull();
    }

    [Theory]
    [InlineData(CoinGeckoWebhookEventTypes.CoinInfoUpdated, typeof(CoinInfoUpdatedData))]
    [InlineData(CoinGeckoWebhookEventTypes.CoinListed, typeof(CoinListedData))]
    [InlineData(CoinGeckoWebhookEventTypes.CoinExchangeAdded, typeof(CoinExchangeAddedData))]
    [InlineData(CoinGeckoWebhookEventTypes.InsightPublished, typeof(Insight))]
    [InlineData(CoinGeckoWebhookEventTypes.NewsPublished, typeof(NewsArticle))]
    public void Parse_maps_each_event_type(string eventType, Type expected)
        => CoinGeckoWebhook.Parse(Encoding.UTF8.GetBytes($$"""{"event_type":"{{eventType}}","data":{"id":"x"} }"""))
            .Data.ShouldNotBeNull().GetType().ShouldBe(expected);

    [Fact]
    public void Parse_keeps_unknown_events_as_raw_json()
    {
        var parsed = CoinGeckoWebhook.Parse("""{"event_type":"cg.future","data":{"a":1}}"""u8);
        parsed.Data.ShouldBeNull();
        parsed.RawData.GetProperty("a").GetInt32().ShouldBe(1);
    }

    [Fact]
    public void Parse_rejects_a_body_without_event_type()
        => Should.Throw<JsonException>(() => CoinGeckoWebhook.Parse("{}"u8));

    private sealed class FixedClock(DateTimeOffset now) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => now;
    }
}
