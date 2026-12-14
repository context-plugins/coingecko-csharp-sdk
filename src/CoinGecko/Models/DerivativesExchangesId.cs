using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using CoinGecko.Core.Extensions;
using CoinGecko.Core.Models;

namespace CoinGecko.Models;

public record DerivativesExchangesId
{
    /// <summary>
    /// Derivatives exchange name
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Derivatives exchange open interest in BTC
    /// </summary>
    [JsonPropertyName("open_interest_btc")]
    public required double? OpenInterestBtc { get; init; }

    /// <summary>
    /// Derivatives exchange trade volume in BTC in 24 hours
    /// </summary>
    [JsonPropertyName("trade_volume_24h_btc")]
    public required string TradeVolume24HBtc
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Number of perpetual pairs in the derivatives exchange
    /// </summary>
    [JsonPropertyName("number_of_perpetual_pairs")]
    public required int NumberOfPerpetualPairs { get; init; }

    /// <summary>
    /// Number of futures pairs in the derivatives exchange
    /// </summary>
    [JsonPropertyName("number_of_futures_pairs")]
    public required int NumberOfFuturesPairs { get; init; }

    /// <summary>
    /// Derivatives exchange image URL
    /// </summary>
    [JsonPropertyName("image")]
    public required string Image
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Derivatives exchange established year
    /// </summary>
    [JsonPropertyName("year_established")]
    public required int? YearEstablished { get; init; }

    /// <summary>
    /// Derivatives exchange incorporated country
    /// </summary>
    [JsonPropertyName("country")]
    public required string? Country { get; init; }

    /// <summary>
    /// Derivatives exchange description
    /// </summary>
    [JsonPropertyName("description")]
    public required string Description
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Derivatives exchange website URL
    /// </summary>
    [JsonPropertyName("url")]
    public required string Url
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Derivative tickers data, available when include_tickers is specified
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tickers")]
    public IReadOnlyList<TickerDerivativesExchangesId>? Tickers { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DerivativesExchangesId? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Name.ValueEquals(other.Name)
            && OpenInterestBtc.ValueEquals(other.OpenInterestBtc)
            && TradeVolume24HBtc.ValueEquals(other.TradeVolume24HBtc)
            && NumberOfPerpetualPairs.ValueEquals(other.NumberOfPerpetualPairs)
            && NumberOfFuturesPairs.ValueEquals(other.NumberOfFuturesPairs)
            && Image.ValueEquals(other.Image)
            && YearEstablished.ValueEquals(other.YearEstablished)
            && Country.ValueEquals(other.Country)
            && Description.ValueEquals(other.Description)
            && Url.ValueEquals(other.Url)
            && Tickers.ValueEquals(other.Tickers)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Name);
        hash.AddValue(OpenInterestBtc);
        hash.AddValue(TradeVolume24HBtc);
        hash.AddValue(NumberOfPerpetualPairs);
        hash.AddValue(NumberOfFuturesPairs);
        hash.AddValue(Image);
        hash.AddValue(YearEstablished);
        hash.AddValue(Country);
        hash.AddValue(Description);
        hash.AddValue(Url);
        hash.AddValue(Tickers);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
