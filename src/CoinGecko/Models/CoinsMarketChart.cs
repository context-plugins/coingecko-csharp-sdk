using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using CoinGecko.Core.Extensions;
using CoinGecko.Core.Models;

namespace CoinGecko.Models;

public record CoinsMarketChart
{
    /// <summary>
    /// Price data points as [timestamp, price] pairs
    /// </summary>
    [JsonPropertyName("prices")]
    public required IReadOnlyList<IReadOnlyList<double>> Prices
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Market cap data points as [timestamp, market_cap] pairs
    /// </summary>
    [JsonPropertyName("market_caps")]
    public required IReadOnlyList<IReadOnlyList<double>> MarketCaps
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Total volume data points as [timestamp, volume] pairs
    /// </summary>
    [JsonPropertyName("total_volumes")]
    public required IReadOnlyList<IReadOnlyList<double>> TotalVolumes
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CoinsMarketChart? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Prices.ValueEquals(other.Prices)
            && MarketCaps.ValueEquals(other.MarketCaps)
            && TotalVolumes.ValueEquals(other.TotalVolumes)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Prices);
        hash.AddValue(MarketCaps);
        hash.AddValue(TotalVolumes);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
