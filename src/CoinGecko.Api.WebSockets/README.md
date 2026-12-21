# CoinGecko.Api.WebSockets

Streaming client for [CoinGecko](https://www.coingecko.com/)'s beta WebSocket API. Requires a paid plan; `SubscribeNewTokensAsync` needs Analyst+.

## Install

```powershell
dotnet add package CoinGecko.Api.WebSockets
```

## Quickstart

```csharp
builder.Services.AddCoinGeckoStream(opts =>
{
    opts.ApiKey = builder.Configuration["CoinGecko:ApiKey"];
    opts.AutoReconnect = true;
});

// Later, in a hosted service:
public sealed class PriceWatcher(ICoinGeckoStream stream)
{
    public async Task StartAsync(CancellationToken ct)
    {
        await stream.ConnectAsync(ct);

        var sub = await stream.SubscribeCoinPricesAsync(
            coinIds: ["bitcoin", "ethereum"],
            vsCurrencies: ["usd"],
            onTick: tick => Console.WriteLine($"{tick.CoinId}: ${tick.Price:N2}"),
            ct: ct);
    }
}
```

## Channels

| Method | Data |
|---|---|
| `SubscribeCoinPricesAsync` | Aggregated coin prices |
| `SubscribeOnchainTokenPricesAsync` | On-chain token prices |
| `SubscribeDexTradesAsync` | Pool swaps |
| `SubscribeDexOhlcvAsync` | Pool OHLCV candles |
| `SubscribeNewTokensAsync` | New tokens and launchpad graduations (Analyst+) |
| `SubscribePoolStatsAsync` | Rolling pool activity windows |

Token and pool keys use the form `network:address`, for example `eth:0x…`. Fields CoinGecko cannot supply arrive as `null`.

## Preview status

CoinGecko's WebSocket API is itself in beta. This package ships in `0.x` until the upstream protocol stabilizes. Expect breaking changes across minor versions.

## License

MIT © msanlisavas
