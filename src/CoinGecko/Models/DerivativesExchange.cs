using System;
using System.Text.Json.Serialization;
using CoinGecko.Core.Models;

namespace CoinGecko.Models;

public record DerivativesExchange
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
    /// Derivatives exchange ID
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Derivatives exchange open interest in BTC
    /// </summary>
    [JsonPropertyName("open_interest_btc")]
    public required double OpenInterestBtc { get; init; }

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

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
