using System.Text.Json.Serialization;

namespace CoinGecko.Api.WebSockets.Ticks;

/// <summary>G4 channel event — a new onchain token or a launchpad graduation.</summary>
public sealed class OnchainNewToken
{
    /// <summary>Channel code (always <c>"G4"</c>).</summary>
    [JsonPropertyName("c")] public string? ChannelCode { get; init; }
    /// <summary>Event type; see <see cref="OnchainNewTokenEventTypes"/>.</summary>
    [JsonPropertyName("ty")] public string? EventType { get; init; }
    /// <summary>Network id.</summary>
    [JsonPropertyName("n")] public string? NetworkId { get; init; }
    /// <summary>Token contract address.</summary>
    [JsonPropertyName("ta")] public string? TokenAddress { get; init; }
    /// <summary>Token name; may be <c>null</c> for brand-new tokens.</summary>
    [JsonPropertyName("tn")] public string? TokenName { get; init; }
    /// <summary>Token symbol; may be <c>null</c> for brand-new tokens.</summary>
    [JsonPropertyName("tsy")] public string? TokenSymbol { get; init; }
    /// <summary>The token's first pool, or the pool it graduated to (<c>null</c> if not yet known).</summary>
    [JsonPropertyName("pa")] public string? PoolAddress { get; init; }
    /// <summary>Launchpad pool the token graduated from; <c>null</c> for other events.</summary>
    [JsonPropertyName("fpa")] public string? FromPoolAddress { get; init; }
    /// <summary>UTC timestamp.</summary>
    public DateTimeOffset Timestamp { get; init; }

    /// <summary>Raw unix seconds.</summary>
    [JsonPropertyName("t")]
    [JsonInclude]
    internal long RawT
    {
        get => Timestamp.ToUnixTimeSeconds();
        init => Timestamp = DateTimeOffset.FromUnixTimeSeconds(value);
    }
}

/// <summary>Event types of the G4 channel.</summary>
public static class OnchainNewTokenEventTypes
{
    /// <summary>A token's first pool was indexed and it is a launchpad pool.</summary>
    public const string LaunchpadNew = "launchpad_new";

    /// <summary>A launchpad token graduated.</summary>
    public const string LaunchpadGraduated = "launchpad_graduated";

    /// <summary>A token's first pool was indexed and it is a regular DEX pool.</summary>
    public const string DexNew = "dex_new";
}
