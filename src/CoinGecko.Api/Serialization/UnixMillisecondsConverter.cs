using System.Text.Json;
using System.Text.Json.Serialization;

namespace CoinGecko.Api.Serialization;

/// <summary>Reads UNIX timestamps expressed in milliseconds. Applied per property where upstream deviates from seconds.</summary>
internal sealed class UnixMillisecondsConverter : JsonConverter<DateTimeOffset>
{
    public override DateTimeOffset Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        => DateTimeOffset.FromUnixTimeMilliseconds((long)reader.GetDecimal());

    public override void Write(Utf8JsonWriter writer, DateTimeOffset value, JsonSerializerOptions options)
        => writer.WriteNumberValue(value.ToUnixTimeMilliseconds());
}
