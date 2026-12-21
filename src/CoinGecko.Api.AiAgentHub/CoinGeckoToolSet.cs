namespace CoinGecko.Api.AiAgentHub;

/// <summary>Flags enum selecting which tool groups <see cref="CoinGeckoAiTools.Create"/> returns.</summary>
[Flags]
public enum CoinGeckoToolSet
{
    /// <summary>No tools.</summary>
    None = 0,
    /// <summary>Coin price lookups (current + historical).</summary>
    CoinPrices = 1 << 0,
    /// <summary>Coin / NFT / exchange search.</summary>
    CoinSearch = 1 << 1,
    /// <summary>Market-cap listings (top N by market cap).</summary>
    MarketData = 1 << 2,
    /// <summary>Trending coins / NFTs / categories.</summary>
    Trending = 1 << 3,
    /// <summary>Coin categories.</summary>
    Categories = 1 << 4,
    /// <summary>NFT collections.</summary>
    Nfts = 1 << 5,
    /// <summary>Derivatives (futures + perpetuals).</summary>
    Derivatives = 1 << 6,
    /// <summary>On-chain DEX / GeckoTerminal data.</summary>
    Onchain = 1 << 7,
    /// <summary>Crypto news (Analyst+).</summary>
    News = 1 << 8,
    /// <summary>Top token holders with optional PnL details (Analyst+).</summary>
    TopHolders = 1 << 9,
    /// <summary>AI-generated coin insights (Analyst+).</summary>
    Insights = 1 << 10,
    /// <summary>Tokenized real-world assets: stocks, commodities and ETFs.</summary>
    Rwas = 1 << 11,
    /// <summary>Fear &amp; Greed index and overall market moves.</summary>
    Sentiment = 1 << 12,
    /// <summary>Public company and government crypto treasuries.</summary>
    Treasuries = 1 << 13,
    /// <summary>On-chain wallet balances and PnL (Analyst+).</summary>
    Wallets = 1 << 14,
    /// <summary>Coin screener over market metrics (Analyst+).</summary>
    CoinScreener = 1 << 15,
    /// <summary>All tool groups.</summary>
    All = CoinPrices | CoinSearch | MarketData | Trending | Categories | Nfts | Derivatives | Onchain | News | TopHolders
        | Insights | Rwas | Sentiment | Treasuries | Wallets | CoinScreener,
}
