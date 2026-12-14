using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using CoinGecko.Core.Extensions;
using CoinGecko.Core.Models;
using CoinGecko.Models.AnyOf;

namespace CoinGecko.Models;

public record AttributesWithSymbol
{
    /// <summary>
    /// Token contract address
    /// </summary>
    [JsonPropertyName("address")]
    public required string Address
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Token name
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Token symbol
    /// </summary>
    [JsonPropertyName("symbol")]
    public required string Symbol
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Token decimals
    /// </summary>
    [JsonPropertyName("decimals")]
    public required int Decimals { get; init; }

    /// <summary>
    /// Token image URL
    /// </summary>
    [JsonPropertyName("image_url")]
    public required string? ImageUrl { get; init; }

    /// <summary>
    /// Token image URLs in different sizes
    /// </summary>
    [JsonPropertyName("image")]
    public required ImageAttributes Image
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Token banner image URL
    /// </summary>
    [JsonPropertyName("banner_image_url")]
    public required string? BannerImageUrl { get; init; }

    /// <summary>
    /// CoinGecko coin ID
    /// </summary>
    [JsonPropertyName("coingecko_coin_id")]
    public required string? CoingeckoCoinId { get; init; }

    /// <summary>
    /// Token websites
    /// </summary>
    [JsonPropertyName("websites")]
    public required IReadOnlyList<string> Websites
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Discord URL
    /// </summary>
    [JsonPropertyName("discord_url")]
    public required string? DiscordUrl { get; init; }

    /// <summary>
    /// Farcaster URL
    /// </summary>
    [JsonPropertyName("farcaster_url")]
    public required string? FarcasterUrl { get; init; }

    /// <summary>
    /// Zora URL
    /// </summary>
    [JsonPropertyName("zora_url")]
    public required string? ZoraUrl { get; init; }

    /// <summary>
    /// Telegram handle
    /// </summary>
    [JsonPropertyName("telegram_handle")]
    public required string? TelegramHandle { get; init; }

    /// <summary>
    /// Twitter handle
    /// </summary>
    [JsonPropertyName("twitter_handle")]
    public required string? TwitterHandle { get; init; }

    /// <summary>
    /// Token description
    /// </summary>
    [JsonPropertyName("description")]
    public required string? Description { get; init; }

    /// <summary>
    /// GeckoTerminal trust score
    /// </summary>
    [JsonPropertyName("gt_score")]
    public required double GtScore { get; init; }

    /// <summary>
    /// GeckoTerminal trust score breakdown
    /// </summary>
    [JsonPropertyName("gt_score_details")]
    public required GtScoreDetails GtScoreDetails
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Whether the token is verified on GeckoTerminal
    /// </summary>
    [JsonPropertyName("gt_verified")]
    public required bool GtVerified { get; init; }

    /// <summary>
    /// Token categories
    /// </summary>
    [JsonPropertyName("categories")]
    public required IReadOnlyList<string> Categories
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// GeckoTerminal category IDs
    /// </summary>
    [JsonPropertyName("gt_category_ids")]
    public required IReadOnlyList<string> GtCategoryIds
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Token holder information
    /// </summary>
    [JsonPropertyName("holders")]
    public required Holders Holders
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Mint authority status
    /// </summary>
    [JsonPropertyName("mint_authority")]
    public required string? MintAuthority { get; init; }

    /// <summary>
    /// Freeze authority status
    /// </summary>
    [JsonPropertyName("freeze_authority")]
    public required string? FreezeAuthority { get; init; }

    /// <summary>
    /// Whether the token is a honeypot (boolean or 'unknown')
    /// </summary>
    [JsonPropertyName("is_honeypot")]
    public required IsHoneypot IsHoneypot
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Developer wallet address
    /// </summary>
    [JsonPropertyName("developer_address")]
    public required string? DeveloperAddress { get; init; }

    /// <summary>
    /// Developer holding as a percentage of total supply
    /// </summary>
    [JsonPropertyName("developer_holding_percentage")]
    public required string? DeveloperHoldingPercentage { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AttributesWithSymbol? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Address.ValueEquals(other.Address)
            && Name.ValueEquals(other.Name)
            && Symbol.ValueEquals(other.Symbol)
            && Decimals.ValueEquals(other.Decimals)
            && ImageUrl.ValueEquals(other.ImageUrl)
            && Image.ValueEquals(other.Image)
            && BannerImageUrl.ValueEquals(other.BannerImageUrl)
            && CoingeckoCoinId.ValueEquals(other.CoingeckoCoinId)
            && Websites.ValueEquals(other.Websites)
            && DiscordUrl.ValueEquals(other.DiscordUrl)
            && FarcasterUrl.ValueEquals(other.FarcasterUrl)
            && ZoraUrl.ValueEquals(other.ZoraUrl)
            && TelegramHandle.ValueEquals(other.TelegramHandle)
            && TwitterHandle.ValueEquals(other.TwitterHandle)
            && Description.ValueEquals(other.Description)
            && GtScore.ValueEquals(other.GtScore)
            && GtScoreDetails.ValueEquals(other.GtScoreDetails)
            && GtVerified.ValueEquals(other.GtVerified)
            && Categories.ValueEquals(other.Categories)
            && GtCategoryIds.ValueEquals(other.GtCategoryIds)
            && Holders.ValueEquals(other.Holders)
            && MintAuthority.ValueEquals(other.MintAuthority)
            && FreezeAuthority.ValueEquals(other.FreezeAuthority)
            && IsHoneypot.ValueEquals(other.IsHoneypot)
            && DeveloperAddress.ValueEquals(other.DeveloperAddress)
            && DeveloperHoldingPercentage.ValueEquals(other.DeveloperHoldingPercentage)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Address);
        hash.AddValue(Name);
        hash.AddValue(Symbol);
        hash.AddValue(Decimals);
        hash.AddValue(ImageUrl);
        hash.AddValue(Image);
        hash.AddValue(BannerImageUrl);
        hash.AddValue(CoingeckoCoinId);
        hash.AddValue(Websites);
        hash.AddValue(DiscordUrl);
        hash.AddValue(FarcasterUrl);
        hash.AddValue(ZoraUrl);
        hash.AddValue(TelegramHandle);
        hash.AddValue(TwitterHandle);
        hash.AddValue(Description);
        hash.AddValue(GtScore);
        hash.AddValue(GtScoreDetails);
        hash.AddValue(GtVerified);
        hash.AddValue(Categories);
        hash.AddValue(GtCategoryIds);
        hash.AddValue(Holders);
        hash.AddValue(MintAuthority);
        hash.AddValue(FreezeAuthority);
        hash.AddValue(IsHoneypot);
        hash.AddValue(DeveloperAddress);
        hash.AddValue(DeveloperHoldingPercentage);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
