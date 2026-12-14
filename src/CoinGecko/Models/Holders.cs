using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using CoinGecko.Core.Extensions;
using CoinGecko.Core.Models;

namespace CoinGecko.Models;

/// <summary>
/// Token holder information
/// </summary>
public record Holders
{
    /// <summary>
    /// Number of holders
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("count")]
    public int? Count { get; init; }

    /// <summary>
    /// Holder distribution percentage (keys vary by chain, e.g. top_10, 11_30, 31_50, rest)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("distribution_percentage")]
    public IReadOnlyDictionary<string, string>? DistributionPercentage
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// Last updated timestamp
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("last_updated")]
    public string? LastUpdated { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Holders? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Count.ValueEquals(other.Count)
            && DistributionPercentage.ValueEquals(other.DistributionPercentage)
            && LastUpdated.ValueEquals(other.LastUpdated)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Count);
        hash.AddValue(DistributionPercentage);
        hash.AddValue(LastUpdated);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
