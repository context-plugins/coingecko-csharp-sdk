using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using CoinGecko.Core.Extensions;
using CoinGecko.Core.Models;

namespace CoinGecko.Models;

public record AttributesDataTokenInfoRecentlyUpdated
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
    public required double? GtScore { get; init; }

    /// <summary>
    /// Metadata last updated timestamp
    /// </summary>
    [JsonPropertyName("metadata_updated_at")]
    public required string MetadataUpdatedAt
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AttributesDataTokenInfoRecentlyUpdated? other)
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
            && CoingeckoCoinId.ValueEquals(other.CoingeckoCoinId)
            && Websites.ValueEquals(other.Websites)
            && DiscordUrl.ValueEquals(other.DiscordUrl)
            && FarcasterUrl.ValueEquals(other.FarcasterUrl)
            && ZoraUrl.ValueEquals(other.ZoraUrl)
            && TelegramHandle.ValueEquals(other.TelegramHandle)
            && TwitterHandle.ValueEquals(other.TwitterHandle)
            && Description.ValueEquals(other.Description)
            && GtScore.ValueEquals(other.GtScore)
            && MetadataUpdatedAt.ValueEquals(other.MetadataUpdatedAt)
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
        hash.AddValue(CoingeckoCoinId);
        hash.AddValue(Websites);
        hash.AddValue(DiscordUrl);
        hash.AddValue(FarcasterUrl);
        hash.AddValue(ZoraUrl);
        hash.AddValue(TelegramHandle);
        hash.AddValue(TwitterHandle);
        hash.AddValue(Description);
        hash.AddValue(GtScore);
        hash.AddValue(MetadataUpdatedAt);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
