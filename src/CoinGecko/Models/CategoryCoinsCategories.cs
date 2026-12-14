using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using CoinGecko.Core.Extensions;
using CoinGecko.Core.Models;

namespace CoinGecko.Models;

public record CategoryCoinsCategories
{
    /// <summary>
    /// Category ID
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Category name
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Category market cap
    /// </summary>
    [JsonPropertyName("market_cap")]
    public required double MarketCap { get; init; }

    /// <summary>
    /// Category market cap change in 24 hours
    /// </summary>
    [JsonPropertyName("market_cap_change_24h")]
    public required double MarketCapChange24H { get; init; }

    /// <summary>
    /// Category description
    /// </summary>
    [JsonPropertyName("content")]
    public required string Content
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// IDs of top 3 coins in the category
    /// </summary>
    [JsonPropertyName("top_3_coins_id")]
    public required IReadOnlyList<string> Top3CoinsId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Image URLs of top 3 coins in the category
    /// </summary>
    [JsonPropertyName("top_3_coins")]
    public required IReadOnlyList<string> Top3Coins
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Category trading volume in 24 hours
    /// </summary>
    [JsonPropertyName("volume_24h")]
    public required double Volume24H { get; init; }

    /// <summary>
    /// Category last updated timestamp
    /// </summary>
    [JsonPropertyName("updated_at")]
    public required string UpdatedAt
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CategoryCoinsCategories? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && Name.ValueEquals(other.Name)
            && MarketCap.ValueEquals(other.MarketCap)
            && MarketCapChange24H.ValueEquals(other.MarketCapChange24H)
            && Content.ValueEquals(other.Content)
            && Top3CoinsId.ValueEquals(other.Top3CoinsId)
            && Top3Coins.ValueEquals(other.Top3Coins)
            && Volume24H.ValueEquals(other.Volume24H)
            && UpdatedAt.ValueEquals(other.UpdatedAt)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Id);
        hash.AddValue(Name);
        hash.AddValue(MarketCap);
        hash.AddValue(MarketCapChange24H);
        hash.AddValue(Content);
        hash.AddValue(Top3CoinsId);
        hash.AddValue(Top3Coins);
        hash.AddValue(Volume24H);
        hash.AddValue(UpdatedAt);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
