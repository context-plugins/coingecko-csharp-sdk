using System;
using System.Text.Json.Serialization;
using CoinGecko.Core.Models;

namespace CoinGecko.Models;

public record Item
{
    /// <summary>
    /// Coin ID
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Coin internal ID
    /// </summary>
    [JsonPropertyName("coin_id")]
    public required int CoinId { get; init; }

    /// <summary>
    /// Coin name
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Coin symbol
    /// </summary>
    [JsonPropertyName("symbol")]
    public required string Symbol
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Coin market cap rank
    /// </summary>
    [JsonPropertyName("market_cap_rank")]
    public required int MarketCapRank { get; init; }

    /// <summary>
    /// Coin thumb image URL
    /// </summary>
    [JsonPropertyName("thumb")]
    public required string Thumb
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Coin small image URL
    /// </summary>
    [JsonPropertyName("small")]
    public required string Small
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Coin large image URL
    /// </summary>
    [JsonPropertyName("large")]
    public required string Large
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Coin web slug
    /// </summary>
    [JsonPropertyName("slug")]
    public required string Slug
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Coin price in BTC
    /// </summary>
    [JsonPropertyName("price_btc")]
    public required double PriceBtc { get; init; }

    /// <summary>
    /// Coin trending rank (0-based)
    /// </summary>
    [JsonPropertyName("score")]
    public required int Score { get; init; }

    [JsonPropertyName("data")]
    public required DataItem Data
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
