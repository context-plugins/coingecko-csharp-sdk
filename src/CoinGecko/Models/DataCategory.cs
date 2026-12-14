using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using CoinGecko.Core.Extensions;
using CoinGecko.Core.Models;

namespace CoinGecko.Models;

public record DataCategory
{
    /// <summary>
    /// Category market cap
    /// </summary>
    [JsonPropertyName("market_cap")]
    public required double MarketCap { get; init; }

    /// <summary>
    /// Category market cap in BTC
    /// </summary>
    [JsonPropertyName("market_cap_btc")]
    public required double MarketCapBtc { get; init; }

    /// <summary>
    /// Category total volume
    /// </summary>
    [JsonPropertyName("total_volume")]
    public required double TotalVolume { get; init; }

    /// <summary>
    /// Category total volume in BTC
    /// </summary>
    [JsonPropertyName("total_volume_btc")]
    public required double TotalVolumeBtc { get; init; }

    /// <summary>
    /// Category market cap change percentage in 24 hours by currency
    /// </summary>
    [JsonPropertyName("market_cap_change_percentage_24h")]
    public required IReadOnlyDictionary<string, double> MarketCapChangePercentage24H
    {
        get;
        init => field = (value ?? throw new ArgumentNullException(nameof(value))).ToOrdinalDictionary();
    }

    /// <summary>
    /// Category sparkline image URL
    /// </summary>
    [JsonPropertyName("sparkline")]
    public required string Sparkline
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DataCategory? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return MarketCap.ValueEquals(other.MarketCap)
            && MarketCapBtc.ValueEquals(other.MarketCapBtc)
            && TotalVolume.ValueEquals(other.TotalVolume)
            && TotalVolumeBtc.ValueEquals(other.TotalVolumeBtc)
            && MarketCapChangePercentage24H.ValueEquals(other.MarketCapChangePercentage24H)
            && Sparkline.ValueEquals(other.Sparkline)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(MarketCap);
        hash.AddValue(MarketCapBtc);
        hash.AddValue(TotalVolume);
        hash.AddValue(TotalVolumeBtc);
        hash.AddValue(MarketCapChangePercentage24H);
        hash.AddValue(Sparkline);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
