using System.Text.Json.Serialization;

namespace CoinGecko.Api.WebSockets.Ticks;

[JsonSourceGenerationOptions(NumberHandling = JsonNumberHandling.AllowReadingFromString)]
[JsonSerializable(typeof(CoinPriceTick))]
[JsonSerializable(typeof(OnchainTokenPriceTick))]
[JsonSerializable(typeof(DexTrade))]
[JsonSerializable(typeof(OnchainOhlcvCandle))]
[JsonSerializable(typeof(OnchainNewToken))]
[JsonSerializable(typeof(OnchainPoolStats))]
internal sealed partial class TicksJsonContext : JsonSerializerContext
{
}
