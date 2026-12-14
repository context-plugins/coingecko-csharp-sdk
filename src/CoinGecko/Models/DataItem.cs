using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using CoinGecko.Core.Extensions;
using CoinGecko.Core.Models;

namespace CoinGecko.Models;

public record DataItem
{
    /// <summary>
    /// Coin price in USD
    /// </summary>
    [JsonPropertyName("price")]
    public required double Price { get; init; }

    /// <summary>
    /// Coin price in BTC
    /// </summary>
    [JsonPropertyName("price_btc")]
    public required string PriceBtc
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Coin price change percentage in 24 hours by currency
    /// </summary>
    [JsonPropertyName("price_change_percentage_24h")]
    public required IReadOnlyDictionary<string, double> PriceChangePercentage24H
    {
        get;
        init => field = (value ?? throw new ArgumentNullException(nameof(value))).ToOrdinalDictionary();
    }

    /// <summary>
    /// Coin market cap in USD
    /// </summary>
    [JsonPropertyName("market_cap")]
    public required string MarketCap
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Coin market cap in BTC
    /// </summary>
    [JsonPropertyName("market_cap_btc")]
    public required string MarketCapBtc
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Coin total volume in USD
    /// </summary>
    [JsonPropertyName("total_volume")]
    public required string TotalVolume
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Coin total volume in BTC
    /// </summary>
    [JsonPropertyName("total_volume_btc")]
    public required string TotalVolumeBtc
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Coin sparkline image URL
    /// </summary>
    [JsonPropertyName("sparkline")]
    public required string Sparkline
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("content")]
    public required Content? Content { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DataItem? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Price.ValueEquals(other.Price)
            && PriceBtc.ValueEquals(other.PriceBtc)
            && PriceChangePercentage24H.ValueEquals(other.PriceChangePercentage24H)
            && MarketCap.ValueEquals(other.MarketCap)
            && MarketCapBtc.ValueEquals(other.MarketCapBtc)
            && TotalVolume.ValueEquals(other.TotalVolume)
            && TotalVolumeBtc.ValueEquals(other.TotalVolumeBtc)
            && Sparkline.ValueEquals(other.Sparkline)
            && Content.ValueEquals(other.Content)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Price);
        hash.AddValue(PriceBtc);
        hash.AddValue(PriceChangePercentage24H);
        hash.AddValue(MarketCap);
        hash.AddValue(MarketCapBtc);
        hash.AddValue(TotalVolume);
        hash.AddValue(TotalVolumeBtc);
        hash.AddValue(Sparkline);
        hash.AddValue(Content);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
