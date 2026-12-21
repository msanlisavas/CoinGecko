using System.Text.Json;
using System.Text.Json.Serialization;
using CoinGecko.Api.Models;

namespace CoinGecko.Api.Serialization;

/// <summary>Reads <c>[timestamp_ms, value, "sentiment"]</c> into <see cref="FearAndGreedPoint"/>.</summary>
internal sealed class FearAndGreedPointConverter : JsonConverter<FearAndGreedPoint>
{
    public override FearAndGreedPoint Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType != JsonTokenType.StartArray)
        {
            throw new JsonException($"Expected StartArray, got {reader.TokenType}.");
        }

        reader.Read();
        var timestamp = DateTimeOffset.FromUnixTimeMilliseconds(reader.GetInt64());
        reader.Read();
        var value = (int)reader.GetDecimal();
        reader.Read();
        string? sentiment = null;
        if (reader.TokenType is JsonTokenType.String or JsonTokenType.Null)
        {
            sentiment = reader.GetString();
            reader.Read();
        }

        if (reader.TokenType != JsonTokenType.EndArray)
        {
            throw new JsonException("Expected [timestamp, value, sentiment].");
        }

        return new FearAndGreedPoint(timestamp, value, sentiment);
    }

    public override void Write(Utf8JsonWriter writer, FearAndGreedPoint value, JsonSerializerOptions options)
    {
        writer.WriteStartArray();
        writer.WriteNumberValue(value.Timestamp.ToUnixTimeMilliseconds());
        writer.WriteNumberValue(value.Value);
        writer.WriteStringValue(value.Sentiment);
        writer.WriteEndArray();
    }
}
