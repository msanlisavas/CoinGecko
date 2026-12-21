using System.Text.Json;
using System.Text.Json.Serialization;
using CoinGecko.Api.Models.Onchain;

namespace CoinGecko.Api.Serialization;

/// <summary>Reads <c>[timestamp, holder_count]</c>, where the timestamp is an ISO-8601 string or UNIX seconds.</summary>
internal sealed class HolderCountPointConverter : JsonConverter<HolderCountPoint>
{
    private static readonly UnixSecondsConverter Timestamps = new();

    public override HolderCountPoint Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType != JsonTokenType.StartArray)
        {
            throw new JsonException($"Expected StartArray, got {reader.TokenType}.");
        }

        reader.Read();
        var timestamp = Timestamps.Read(ref reader, typeof(DateTimeOffset), options);
        reader.Read();
        var holders = reader.GetInt64();
        reader.Read();
        if (reader.TokenType != JsonTokenType.EndArray)
        {
            throw new JsonException("Expected 2-element array.");
        }

        return new HolderCountPoint(timestamp, holders);
    }

    public override void Write(Utf8JsonWriter writer, HolderCountPoint value, JsonSerializerOptions options)
    {
        writer.WriteStartArray();
        Timestamps.Write(writer, value.Timestamp, options);
        writer.WriteNumberValue(value.Holders);
        writer.WriteEndArray();
    }
}
