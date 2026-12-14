using System;
using System.Text.Json.Serialization;
using CoinGecko.Core.Models;

namespace CoinGecko.Models;

public record PingServer
{
    /// <summary>
    /// API server status message
    /// </summary>
    [JsonPropertyName("gecko_says")]
    public required string GeckoSays
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
