using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using CoinGecko.Core.Extensions;
using CoinGecko.Core.Models;

namespace CoinGecko.Models;

public record CategoryTrendingSearch
{
    /// <summary>
    /// Category ID
    /// </summary>
    [JsonPropertyName("id")]
    public required int Id { get; init; }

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
    /// Top 3 coins image URLs in the category
    /// </summary>
    [JsonPropertyName("top_3_coins_images")]
    public required IReadOnlyList<string> Top3CoinsImages
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Category market cap 1 hour change
    /// </summary>
    [JsonPropertyName("market_cap_1h_change")]
    public required double MarketCap1HChange { get; init; }

    /// <summary>
    /// Category web slug
    /// </summary>
    [JsonPropertyName("slug")]
    public required string Slug
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Number of coins in the category
    /// </summary>
    [JsonPropertyName("coins_count")]
    public required string CoinsCount
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("data")]
    public required DataCategory Data
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CategoryTrendingSearch? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && Name.ValueEquals(other.Name)
            && Top3CoinsImages.ValueEquals(other.Top3CoinsImages)
            && MarketCap1HChange.ValueEquals(other.MarketCap1HChange)
            && Slug.ValueEquals(other.Slug)
            && CoinsCount.ValueEquals(other.CoinsCount)
            && Data.ValueEquals(other.Data)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Id);
        hash.AddValue(Name);
        hash.AddValue(Top3CoinsImages);
        hash.AddValue(MarketCap1HChange);
        hash.AddValue(Slug);
        hash.AddValue(CoinsCount);
        hash.AddValue(Data);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
