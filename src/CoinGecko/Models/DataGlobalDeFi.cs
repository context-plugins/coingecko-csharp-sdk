using System;
using System.Text.Json.Serialization;
using CoinGecko.Core.Models;

namespace CoinGecko.Models;

public record DataGlobalDeFi
{
    /// <summary>
    /// DeFi market cap
    /// </summary>
    [JsonPropertyName("defi_market_cap")]
    public required string DefiMarketCap
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// ETH market cap
    /// </summary>
    [JsonPropertyName("eth_market_cap")]
    public required string EthMarketCap
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// DeFi to ETH ratio
    /// </summary>
    [JsonPropertyName("defi_to_eth_ratio")]
    public required string DefiToEthRatio
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// DeFi trading volume in 24 hours
    /// </summary>
    [JsonPropertyName("trading_volume_24h")]
    public required string TradingVolume24H
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// DeFi dominance percentage
    /// </summary>
    [JsonPropertyName("defi_dominance")]
    public required string DefiDominance
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// DeFi top coin name
    /// </summary>
    [JsonPropertyName("top_coin_name")]
    public required string TopCoinName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// DeFi top coin dominance percentage
    /// </summary>
    [JsonPropertyName("top_coin_defi_dominance")]
    public required double TopCoinDefiDominance { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
