using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using CoinGecko.Core.Extensions;
using CoinGecko.Core.Models;

namespace CoinGecko.Models;

public record MultiPoolAddressData
{
    [JsonPropertyName("data")]
    public required IReadOnlyList<PoolAddressItem> Data
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Included related resources, present when include parameter is specified
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("included")]
    public IReadOnlyList<Included>? Included { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(MultiPoolAddressData? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Data.ValueEquals(other.Data)
            && Included.ValueEquals(other.Included)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Data);
        hash.AddValue(Included);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
