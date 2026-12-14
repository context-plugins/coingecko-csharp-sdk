using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using CoinGecko.Core.Extensions;
using CoinGecko.Core.Models;

namespace CoinGecko.Models;

public record AttributesDataOhlcv
{
    /// <summary>
    /// OHLCV data as [timestamp, open, high, low, close, volume] arrays
    /// </summary>
    [JsonPropertyName("ohlcv_list")]
    public required IReadOnlyList<IReadOnlyList<double>> OhlcvList
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AttributesDataOhlcv? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return OhlcvList.ValueEquals(other.OhlcvList)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(OhlcvList);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
