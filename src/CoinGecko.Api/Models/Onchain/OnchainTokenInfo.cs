using System.Text.Json.Serialization;
using CoinGecko.Api.Serialization;
using CoinGecko.Api.Serialization.JsonApi;

namespace CoinGecko.Api.Models.Onchain;

/// <summary>Token metadata from <c>/tokens/{address}/info</c>.</summary>
public sealed class OnchainTokenInfo : IHasRelationships
{
    /// <summary>Resource id.</summary>
    [JsonPropertyName("id")] public string? Id { get; init; }
    /// <summary>Resource type.</summary>
    [JsonPropertyName("type")] public string? Type { get; init; }
    /// <summary>Extended metadata attributes.</summary>
    [JsonPropertyName("attributes")] public OnchainTokenInfoAttributes? Attributes { get; init; }

    /// <summary>References to related resources. Which ones are present depends on the endpoint.</summary>
    [JsonPropertyName("relationships")] public OnchainTokenInfoRelationships? Relationships { get; init; }

    IEnumerable<JsonApiResourceRef?> IHasRelationships.References => [Relationships?.Network?.Data, Relationships?.Pool?.Data];
}

/// <summary>Extended token metadata (description, websites, socials).</summary>
public sealed class OnchainTokenInfoAttributes
{
    /// <summary>Token address.</summary>
    [JsonPropertyName("address")] public string? Address { get; init; }
    /// <summary>Name.</summary>
    [JsonPropertyName("name")] public string? Name { get; init; }
    /// <summary>Symbol.</summary>
    [JsonPropertyName("symbol")] public string? Symbol { get; init; }
    /// <summary>Description.</summary>
    [JsonPropertyName("description")] public string? Description { get; init; }
    /// <summary>Image URL.</summary>
    [JsonPropertyName("image_url")] public string? ImageUrl { get; init; }
    /// <summary>Websites array.</summary>
    [JsonPropertyName("websites")] public IReadOnlyList<string>? Websites { get; init; }
    /// <summary>Discord URL.</summary>
    [JsonPropertyName("discord_url")] public string? DiscordUrl { get; init; }
    /// <summary>Telegram handle.</summary>
    [JsonPropertyName("telegram_handle")] public string? TelegramHandle { get; init; }
    /// <summary>Twitter handle.</summary>
    [JsonPropertyName("twitter_handle")] public string? TwitterHandle { get; init; }
    /// <summary>CoinGecko coin id (if mapped).</summary>
    [JsonPropertyName("coingecko_coin_id")] public string? CoingeckoCoinId { get; init; }
    /// <summary>Categories the token belongs to.</summary>
    [JsonPropertyName("categories")] public IReadOnlyList<string>? Categories { get; init; }
    /// <summary>Tags.</summary>
    [JsonPropertyName("gt_categories_id")] public IReadOnlyList<string>? GtCategoriesId { get; init; }
    /// <summary>Token decimals.</summary>
    [JsonPropertyName("decimals")] public int? Decimals { get; init; }
    /// <summary>Token image URLs in different sizes.</summary>
    [JsonPropertyName("image")] public CoinImage? Image { get; init; }
    /// <summary>Token banner image URL.</summary>
    [JsonPropertyName("banner_image_url")] public string? BannerImageUrl { get; init; }
    /// <summary>Farcaster URL.</summary>
    [JsonPropertyName("farcaster_url")] public string? FarcasterUrl { get; init; }
    /// <summary>Zora URL.</summary>
    [JsonPropertyName("zora_url")] public string? ZoraUrl { get; init; }
    /// <summary>GeckoTerminal trust score.</summary>
    [JsonPropertyName("gt_score")] public decimal? GtScore { get; init; }
    /// <summary>GeckoTerminal trust score breakdown.</summary>
    [JsonPropertyName("gt_score_details")] public GtScoreDetails? GtScoreDetails { get; init; }
    /// <summary>Whether the token is verified on GeckoTerminal.</summary>
    [JsonPropertyName("gt_verified")] public bool? GtVerified { get; init; }
    /// <summary>GeckoTerminal category IDs.</summary>
    [JsonPropertyName("gt_category_ids")] public IReadOnlyList<string>? GtCategoryIds { get; init; }
    /// <summary>Token holder information.</summary>
    [JsonPropertyName("holders")] public OnchainTokenHolders? Holders { get; init; }
    /// <summary>Mint authority status.</summary>
    [JsonPropertyName("mint_authority")] public string? MintAuthority { get; init; }
    /// <summary>Freeze authority status.</summary>
    [JsonPropertyName("freeze_authority")] public string? FreezeAuthority { get; init; }
    /// <summary>Whether the token is a honeypot (boolean or 'unknown').</summary>
    [JsonConverter(typeof(BooleanOrStringConverter))]
    [JsonPropertyName("is_honeypot")] public string? IsHoneypot { get; init; }
    /// <summary>Whether the token's name or symbol matches the GeckoTerminal NSFW keyword list.</summary>
    [JsonPropertyName("is_nsfw")] public bool? IsNsfw { get; init; }
    /// <summary>Developer wallet address.</summary>
    [JsonPropertyName("developer_address")] public string? DeveloperAddress { get; init; }
    /// <summary>Developer holding as a percentage of total supply.</summary>
    [JsonPropertyName("developer_holding_percentage")] public decimal? DeveloperHoldingPercentage { get; init; }
    /// <summary>Launchpad details for pump-style tokens.</summary>
    [JsonPropertyName("launchpad_details")] public LaunchpadDetails? LaunchpadDetails { get; init; }
    /// <summary>Metadata last updated timestamp.</summary>
    [JsonPropertyName("metadata_updated_at")] public DateTimeOffset? MetadataUpdatedAt { get; init; }
}

/// <summary>Relationships of <see cref="OnchainTokenInfo"/>.</summary>
public sealed class OnchainTokenInfoRelationships
{
    /// <summary>Network the token lives on.</summary>
    [JsonPropertyName("network")] public JsonApiRelationship? Network { get; init; }

    /// <summary>Pool the token was looked up through.</summary>
    [JsonPropertyName("pool")] public JsonApiRelationship? Pool { get; init; }
}
