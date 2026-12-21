using System.Text.Json;
using System.Text.Json.Serialization;
using CoinGecko.Api.Models;

namespace CoinGecko.Api.Serialization;

/// <summary>Reads a heatmap run <c>[from_ms, to_ms, price, value]</c> into <see cref="LiquidationRun"/>.</summary>
internal sealed class LiquidationRunConverter : JsonConverter<LiquidationRun>
{
    public override LiquidationRun Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType != JsonTokenType.StartArray)
        {
            throw new JsonException($"Expected StartArray, got {reader.TokenType}.");
        }

        reader.Read();
        var from = reader.GetInt64();
        reader.Read();
        var to = reader.GetInt64();
        reader.Read();
        var price = reader.GetDecimal();
        reader.Read();
        var value = reader.GetDecimal();
        reader.Read();
        if (reader.TokenType != JsonTokenType.EndArray)
        {
            throw new JsonException("Expected 4-element array.");
        }

        return new LiquidationRun(DateTimeOffset.FromUnixTimeMilliseconds(from), DateTimeOffset.FromUnixTimeMilliseconds(to), price, value);
    }

    public override void Write(Utf8JsonWriter writer, LiquidationRun value, JsonSerializerOptions options)
    {
        writer.WriteStartArray();
        writer.WriteNumberValue(value.From.ToUnixTimeMilliseconds());
        writer.WriteNumberValue(value.To.ToUnixTimeMilliseconds());
        writer.WriteNumberValue(value.Price);
        writer.WriteNumberValue(value.Value);
        writer.WriteEndArray();
    }
}
