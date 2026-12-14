using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using CoinGecko.Core.Extensions;
using CoinGecko.Core.Models;

namespace CoinGecko.Models;

public record TrendingSearch
{
    [JsonPropertyName("coins")]
    public required IReadOnlyList<CoinTrendingSearch> Coins
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("nfts")]
    public required IReadOnlyList<NftTrendingSearch> Nfts
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("categories")]
    public required IReadOnlyList<CategoryTrendingSearch> Categories
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(TrendingSearch? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Coins.ValueEquals(other.Coins)
            && Nfts.ValueEquals(other.Nfts)
            && Categories.ValueEquals(other.Categories)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Coins);
        hash.AddValue(Nfts);
        hash.AddValue(Categories);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
