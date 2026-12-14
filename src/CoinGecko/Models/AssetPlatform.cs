using System;
using System.Text.Json.Serialization;
using CoinGecko.Core.Models;

namespace CoinGecko.Models;

public record AssetPlatform
{
    /// <summary>
    /// Asset platform ID
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Chainlist's chain ID
    /// </summary>
    [JsonPropertyName("chain_identifier")]
    public required double? ChainIdentifier { get; init; }

    /// <summary>
    /// Chain name
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Chain shortname
    /// </summary>
    [JsonPropertyName("shortname")]
    public required string Shortname
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Chain native coin ID
    /// </summary>
    [JsonPropertyName("native_coin_id")]
    public required string? NativeCoinId { get; init; }

    /// <summary>
    /// Asset platform image URLs
    /// </summary>
    [JsonPropertyName("image")]
    public required ImageAssetPlatform Image
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
