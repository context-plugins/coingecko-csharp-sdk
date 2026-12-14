using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using CoinGecko.Core.Extensions;
using CoinGecko.Core.Models;

namespace CoinGecko.Models;

/// <summary>
/// Market data at the given date
/// </summary>
public record MarketData
{
    /// <summary>
    /// Current price keyed by currency
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("current_price")]
    public IReadOnlyDictionary<string, double>? CurrentPrice
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// Market capitalization keyed by currency
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("market_cap")]
    public IReadOnlyDictionary<string, double>? MarketCap
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// Total trading volume keyed by currency
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("total_volume")]
    public IReadOnlyDictionary<string, double>? TotalVolume
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(MarketData? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return CurrentPrice.ValueEquals(other.CurrentPrice)
            && MarketCap.ValueEquals(other.MarketCap)
            && TotalVolume.ValueEquals(other.TotalVolume)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(CurrentPrice);
        hash.AddValue(MarketCap);
        hash.AddValue(TotalVolume);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
