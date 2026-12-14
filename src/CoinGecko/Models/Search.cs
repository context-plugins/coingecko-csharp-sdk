using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using CoinGecko.Core.Extensions;
using CoinGecko.Core.Models;

namespace CoinGecko.Models;

public record Search
{
    [JsonPropertyName("coins")]
    public required IReadOnlyList<Coin> Coins
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("exchanges")]
    public required IReadOnlyList<Exchange> Exchanges
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("icos")]
    public required IReadOnlyList<IReadOnlyDictionary<string, JsonElement>> Icos
    {
        get;
        init => field = (value ?? throw new ArgumentNullException(nameof(value))).ToOrdinalDictionaries();
    }

    [JsonPropertyName("categories")]
    public required IReadOnlyList<Category> Categories
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("nfts")]
    public required IReadOnlyList<Nft> Nfts
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Search? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Coins.ValueEquals(other.Coins)
            && Exchanges.ValueEquals(other.Exchanges)
            && Icos.ValueEquals(other.Icos)
            && Categories.ValueEquals(other.Categories)
            && Nfts.ValueEquals(other.Nfts)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Coins);
        hash.AddValue(Exchanges);
        hash.AddValue(Icos);
        hash.AddValue(Categories);
        hash.AddValue(Nfts);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
