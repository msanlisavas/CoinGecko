# Changelog

All notable changes to the packages in this repository are tracked here. The format follows [Keep a Changelog](https://keepachangelog.com/en/1.1.0/), and packages follow [Semantic Versioning](https://semver.org/) — note that `0.x` releases may include breaking changes in a minor bump.

Each package is versioned independently. Tag patterns:

- `v{semver}-api` → `CoinGecko.Api`
- `v{semver}-preview-websockets` → `CoinGecko.Api.WebSockets`
- `v{semver}-preview-aiagenthub` → `CoinGecko.Api.AiAgentHub`
- `v{semver}-preview-mcp` → `CoinGecko.Api.AiAgentHub.Mcp`

---

## CoinGecko.Api

### 0.3.0 — 2026-12-22

Brings the client in line with the December 2026 API reference: all 111 documented endpoints, with every documented response field mapped.

#### Added
- **Real-world assets** — `client.Rwas`: list, markets, detail, tickers, market chart, issuers.
- **Public treasuries** — `client.Treasury`: entities, company and government holdings by coin, entity detail, holding chart, transactions.
- **Webhooks** — `CoinGecko.Api.Webhooks.CoinGeckoWebhook` verifies signatures and parses the six event types.
- **Wallets** — `Onchain.GetWalletBalancesAsync`, `GetWalletPnlAsync`, `GetWalletPnlChartAsync`, `GetWalletTransfersAsync`, `GetWalletTradesAsync`.
- **On-chain** — trades by time range, pool liquidity events, network stats chart, multi-network tokens and prices.
- **Derivatives** — underlyings with open interest and funding, liquidation heatmap and map, ticker paging.
- **Coins** — `GetMegafilterAsync` screener and `GetSupplyBreakdownAsync`.
- **Other endpoints** — `Global.GetFearAndGreedChartAsync`, `News.GetInsightsAsync`, `Simple.GetExchangeRatesAsync`, `Nfts.GetContractMarketChartAsync`.
- **Cursor paging** — `CursorPage<T>` with `NextCursor`, and `Enumerate…Async` methods that follow it.
- **Included resources** — attributes returned through `include` are attached to the matching relationship.
- Response fields that were missing on existing models, and query parameters that were missing on existing methods.

#### Changed (breaking)
- `GetPoolTradesAsync` and `GetTokenTradesAsync` return `CursorPage<OnchainTrade>` and take `OnchainTradesOptions` instead of `minVolumeUsd`.
- `GetTopTradersAsync` returns `OnchainTopTraders` (read `Attributes.Traders`).
- `GetPoolInfoAsync` returns `OnchainTokenInfo[]`; `PoolInfo` and `OnchainTokenMetadata` are removed.
- `GetHoldersChartAsync` takes a `MarketChartRange`, and its points are `HolderCountPoint`.
- Token lookups take `OnchainTokenOptions`.
- `OnchainMegafilterOptions` now matches the documented filters; the undocumented properties are gone.
- `Coins.GetOhlcRangeAsync` takes `interval` (default `"daily"`) and no longer takes `precision`, which the API does not support.
- `Nft.BannerImage` is a `string`, and `DerivativeExchangeDetail.Tickers` has its own type.
- Several methods gained optional parameters before `ct`. Pass the token as `ct:` if you passed it by position.
- Plan checks follow the current plan table:
  - Basic → Analyst: NFT markets, charts and tickers; exchange volume range; global market cap chart; new coin listings; on-chain categories, category pools, trending search, token OHLCV and trades, holders chart, top holders and top traders.
  - Analyst → Enterprise: circulating and total supply charts.
  - No longer gated: company treasury holdings, token lists.

#### Fixed
- Supply charts, pool info, top traders and the holders chart did not match the real response shape.
- Exchange volume ranges failed on timestamps written as `1767282600000.0`.

#### Deprecated upstream
- CoinGecko no longer returns community and developer data. The properties remain but stay empty.

#### Upcoming CoinGecko changes
- 2027-01-06: holder data is removed on seven more networks.
- 2027-01-11: the API accepts TLS 1.3 only.
- 2027-01-20: tickers and four treasury endpoints require Analyst+; on-chain pool lists return page 1 only on Demo and Basic. The client does not enforce these yet.

### 0.2.0 — 2026-04-28

Tracks the CoinGecko API additions announced in the April 2026 newsletter.

#### Added
- **Crypto News API** — new `INewsClient` exposing `GET /news` with full query options (`page`, `per_page`, `coin_id`, `language`, `type`). Plan-gated to Analyst+ via `[RequiresPlan]`. Wired into `ICoinGeckoClient.News`.
- **Outstanding Token Value (OTV)** — `outstanding_supply` and `outstanding_token_value_usd` on `CoinMarketData` and `OnchainTokenAttributes`.
- **`gt_verified` flag** — on `OnchainTokenAttributes` and `PoolAttributes` to surface GeckoTerminal verification.
- **`OnchainTopHoldersOptions`** — new options record exposing `Holders` (count or `"max"`) and `IncludePnlDetails`.
- **Strongly typed `OnchainTopHolder`** — now carries `Rank`, `Address`, `Label`, `Amount`, `Percentage`, `Value`, plus `AverageBuyPriceUsd`, `TotalBuyCount`, `TotalSellCount`, `RealizedPnlUsd`, `RealizedPnlPercentage`, `UnrealizedPnlUsd`, `UnrealizedPnlPercentage`, and `ExplorerUrl`.
- **`OnchainTopHolders` envelope** — new wrapper type mapping the actual `data.attributes.{last_updated_at, holders[]}` shape returned by the endpoint.
- **`CoinGeckoPaidMockFixture`** (test infra) — Pro-plan fixture for WireMock tests of plan-gated endpoints.

#### Changed (breaking)
- `IOnchainClient.GetTopHoldersAsync` return type changed from `Task<OnchainTopHolder[]>` to `Task<OnchainTopHolders>`. The previous shape was a placeholder that did not match the live API response (which returns a single envelope object containing the holder array under `attributes.holders`, not a top-level array). Migration: read `result.Attributes?.Holders` instead of indexing the result directly. The method also gains an optional `OnchainTopHoldersOptions? options` parameter (defaults to `null`).
- `OnchainTopHolder.Attributes` (previously `JsonObject?`) is removed. The fields formerly nested under `attributes` are now first-class properties on `OnchainTopHolder` itself.

#### Notes
- **Hourly market-chart intervals** were already supported via the existing `string? interval` parameter on the Coins market-chart methods (`"hourly"` is now a valid value across all plans).
- **Multi-currency WebSocket** (CGSimplePrice `vs_currencies`) was already wired on `SubscribeCoinPricesAsync(coinIds, vsCurrencies, …)` — no SDK change required.

### 0.1.1 — 2026-04-21
- Live-Demo compatibility fixes: tolerant decimal parsing, ISO-8601 date handling, string category ids, float-typed counts, volume chart edge cases, error-handler regression. See [release notes](https://github.com/msanlisavas/CoinGecko/releases/tag/v0.1.1-api).

### 0.1.0 — 2026-04-21
- Initial release. 14 sub-clients across Coins, NFTs, Exchanges, Derivatives, Categories, AssetPlatforms, Companies, Simple, Global, Search, Trending, Onchain (GeckoTerminal), Key, Ping. Plan-aware HTTP pipeline with `[RequiresPlan]` gating, source-generated JSON, AOT/trim-safe, retry + rate-limit handlers.

---

## CoinGecko.Api.AiAgentHub

### 0.3.1-preview — 2026-12-22

#### Fixed
- The package now depends on `CoinGecko.Api` 0.3.0. It named a `0.3.0-preview` version that does not exist, which caused warning `NU1603` on restore. No code changes.

### 0.3.0-preview — 2026-12-22

#### Added
- Eight tools: `get_coin_insights`, `get_market_sentiment`, `get_rwa_markets`, `get_treasury_holders`, `get_derivatives_overview`, `screen_coins`, `get_wallet_balances`, `get_wallet_pnl`.
- `CoinGeckoToolSet` flags `Insights`, `Rwas`, `Sentiment`, `Treasuries`, `Wallets` and `CoinScreener`.

#### Changed
- `CoinGeckoToolSet.All` includes the new flags, so `Create` returns 19 tools by default (14 with `IncludeOnchainTools = false`).
- `get_top_token_holders` needs an Analyst plan, following CoinGecko.
- Requires `CoinGecko.Api` 0.3.0.

#### Security
- Requires `System.Text.Json` 10.0.16, which fixes a denial-of-service vulnerability ([GHSA-jhxf-6qff-p2jg](https://github.com/advisories/GHSA-jhxf-6qff-p2jg)).

### 0.2.0-preview — 2026-04-28

#### Added
- **`get_crypto_news` tool** — `CoinGeckoTools.GetCryptoNews(client, coinId?, language?, maxArticles)` returns a lean `NewsSummary[]` projection (title/url/author/postedAt/sourceName/type/relatedCoinIds). Registered under the new `CoinGeckoToolSet.News` flag.
- **`get_top_token_holders` tool** — `CoinGeckoTools.GetTopTokenHolders(client, network, tokenAddress, topN, includePnl)` returns a `TopHolderSummary[]` projection with rank/address/balance/percentage/USD value, plus average buy price and realized/unrealized PnL when `includePnl=true`. Registered under the new `CoinGeckoToolSet.TopHolders` flag and gated by `IncludeOnchainTools`.
- **Projections** — `Projections/NewsSummary.cs` and `Projections/TopHolderSummary.cs` records for LLM consumption.

#### Changed
- `CoinGeckoToolSet.All` now includes `News | TopHolders` in addition to the existing flags. The default tool count returned by `CoinGeckoAiTools.Create` rose from 9 to 11 (8 with `IncludeOnchainTools = false`).

### 0.1.1-preview — 2026-04-21
- Live-Demo compatibility (consumes `CoinGecko.Api 0.1.1`).

### 0.1.0-preview — 2026-04-21
- Initial release. `Microsoft.Extensions.AI` `AIFunction` tools backed by the REST client. 9 tools covering coin prices, search, top markets, trending, categories, NFTs, derivatives, and on-chain pools/token prices.

---

## CoinGecko.Api.WebSockets

### 0.3.1-preview — 2026-12-22

#### Fixed
- The package now depends on `CoinGecko.Api` 0.3.0. It named a `0.3.0-preview` version that does not exist, which caused warning `NU1603` on restore. No code changes.

### 0.3.0-preview — 2026-12-22

The client now follows the published protocol. Earlier versions sent payload keys and expected frame shapes that differ from it, so upgrading is recommended. This release is tested against a local server built from the documentation, not against the live stream.

#### Added
- `SubscribeNewTokensAsync` (G4, Analyst+) and `SubscribePoolStatsAsync` (G5).
- New tick fields: 7d/30d/60d/1y change, circulating supply and FDV on coin prices; market cap, volume, reserves and pool on token prices; sender and block number on trades.

#### Changed (breaking)
- `CoinPriceTick.Price` and the candle prices are nullable, because CoinGecko may send `null`.
- `OnchainTokenPriceTick.PriceNative` and `FdvUsd` are removed; the channel does not send them.

#### Fixed
- Subscription payload keys, the subscribe identifier and the routing of incoming frames.
- Disposing a subscription no longer drops keys that another subscription still uses.
- A close from the server now triggers a reconnect, and a malformed frame no longer stops the stream.

### 0.1.1-preview — 2026-04-21
- Bundled with the `CoinGecko.Api 0.1.1` patch release. No streaming-side changes.

### 0.1.0-preview — 2026-04-21
- Initial release. WebSocket beta client with four typed channels: `CGSimplePrice` (C1), `OnchainSimpleTokenPrice` (G1), `OnchainTrade` (G2), `OnchainOHLCV` (G3). Auto-reconnect, heartbeat, restorable subscriptions.

---

## CoinGecko.Api.AiAgentHub.Mcp

### 0.1.2-preview — 2026-12-22

#### Security
- Requires `System.Text.Json` 10.0.16, which fixes a denial-of-service vulnerability ([GHSA-jhxf-6qff-p2jg](https://github.com/advisories/GHSA-jhxf-6qff-p2jg)). No code changes.

### 0.1.1-preview — 2026-04-21
- Bundled with the `CoinGecko.Api 0.1.1` patch release. No MCP-client changes.

### 0.1.0-preview — 2026-04-21
- Initial release. Client for CoinGecko's hosted MCP server (`mcp.api.coingecko.com` / `mcp.pro-api.coingecko.com`). Wraps remote tools as `Microsoft.Extensions.AI.AIFunction` instances.
