namespace CoinGecko.Api.WebSockets.Internal;

/// <summary>What one subscriber asked for; kept so it can be undone or replayed after a reconnect.</summary>
/// <param name="Channel">Channel name.</param>
/// <param name="Keys">Coins, tokens, pools or networks being streamed.</param>
/// <param name="SetJson">Payload that adds the keys, or <c>null</c> when the channel uses one shared filter.</param>
/// <param name="BuildUnset">Builds the payload that removes keys, or <c>null</c> when the channel uses one shared filter.</param>
internal sealed record ChannelSubscription(
    string Channel, IReadOnlyList<string> Keys, string? SetJson, Func<IReadOnlyList<string>, string>? BuildUnset)
{
    /// <summary>Separates otherwise equal keys, e.g. the same pool at two OHLCV intervals.</summary>
    public string? Scope { get; init; }

    /// <summary>Event types requested on the new-token channel.</summary>
    public IReadOnlyList<string> EventTypes { get; init; } = [];
}
