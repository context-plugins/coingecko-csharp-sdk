using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using CoinGecko.Core.Extensions;
using CoinGecko.Core.Models;

namespace CoinGecko.Models;

public record Data
{
    /// <summary>
    /// Number of active cryptocurrencies
    /// </summary>
    [JsonPropertyName("active_cryptocurrencies")]
    public required int ActiveCryptocurrencies { get; init; }

    /// <summary>
    /// Number of upcoming ICOs
    /// </summary>
    [JsonPropertyName("upcoming_icos")]
    public required int UpcomingIcos { get; init; }

    /// <summary>
    /// Number of ongoing ICOs
    /// </summary>
    [JsonPropertyName("ongoing_icos")]
    public required int OngoingIcos { get; init; }

    /// <summary>
    /// Number of ended ICOs
    /// </summary>
    [JsonPropertyName("ended_icos")]
    public required int EndedIcos { get; init; }

    /// <summary>
    /// Number of exchanges
    /// </summary>
    [JsonPropertyName("markets")]
    public required int Markets { get; init; }

    /// <summary>
    /// Total cryptocurrency market cap by currency
    /// </summary>
    [JsonPropertyName("total_market_cap")]
    public required IReadOnlyDictionary<string, double> TotalMarketCap
    {
        get;
        init => field = (value ?? throw new ArgumentNullException(nameof(value))).ToOrdinalDictionary();
    }

    /// <summary>
    /// Total cryptocurrency volume by currency
    /// </summary>
    [JsonPropertyName("total_volume")]
    public required IReadOnlyDictionary<string, double> TotalVolume
    {
        get;
        init => field = (value ?? throw new ArgumentNullException(nameof(value))).ToOrdinalDictionary();
    }

    /// <summary>
    /// Market cap percentage by coin
    /// </summary>
    [JsonPropertyName("market_cap_percentage")]
    public required IReadOnlyDictionary<string, double> MarketCapPercentage
    {
        get;
        init => field = (value ?? throw new ArgumentNullException(nameof(value))).ToOrdinalDictionary();
    }

    /// <summary>
    /// Market cap change percentage in 24 hours in USD
    /// </summary>
    [JsonPropertyName("market_cap_change_percentage_24h_usd")]
    public required double MarketCapChangePercentage24HUsd { get; init; }

    /// <summary>
    /// Volume change percentage in 24 hours in USD
    /// </summary>
    [JsonPropertyName("volume_change_percentage_24h_usd")]
    public required double VolumeChangePercentage24HUsd { get; init; }

    /// <summary>
    /// Last updated time in UNIX timestamp
    /// </summary>
    [JsonPropertyName("updated_at")]
    public required int UpdatedAt { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Data? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ActiveCryptocurrencies.ValueEquals(other.ActiveCryptocurrencies)
            && UpcomingIcos.ValueEquals(other.UpcomingIcos)
            && OngoingIcos.ValueEquals(other.OngoingIcos)
            && EndedIcos.ValueEquals(other.EndedIcos)
            && Markets.ValueEquals(other.Markets)
            && TotalMarketCap.ValueEquals(other.TotalMarketCap)
            && TotalVolume.ValueEquals(other.TotalVolume)
            && MarketCapPercentage.ValueEquals(other.MarketCapPercentage)
            && MarketCapChangePercentage24HUsd.ValueEquals(other.MarketCapChangePercentage24HUsd)
            && VolumeChangePercentage24HUsd.ValueEquals(other.VolumeChangePercentage24HUsd)
            && UpdatedAt.ValueEquals(other.UpdatedAt)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ActiveCryptocurrencies);
        hash.AddValue(UpcomingIcos);
        hash.AddValue(OngoingIcos);
        hash.AddValue(EndedIcos);
        hash.AddValue(Markets);
        hash.AddValue(TotalMarketCap);
        hash.AddValue(TotalVolume);
        hash.AddValue(MarketCapPercentage);
        hash.AddValue(MarketCapChangePercentage24HUsd);
        hash.AddValue(VolumeChangePercentage24HUsd);
        hash.AddValue(UpdatedAt);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
