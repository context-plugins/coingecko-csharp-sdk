using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using CoinGecko.Core.Extensions;
using CoinGecko.Core.Models;

namespace CoinGecko.Models;

public record GovernmentTreasury
{
    /// <summary>
    /// Total crypto holdings
    /// </summary>
    [JsonPropertyName("total_holdings")]
    public required double TotalHoldings { get; init; }

    /// <summary>
    /// Total crypto holdings value in USD
    /// </summary>
    [JsonPropertyName("total_value_usd")]
    public required double TotalValueUsd { get; init; }

    /// <summary>
    /// Market cap dominance percentage
    /// </summary>
    [JsonPropertyName("market_cap_dominance")]
    public required double MarketCapDominance { get; init; }

    /// <summary>
    /// List of governments holding crypto
    /// </summary>
    [JsonPropertyName("governments")]
    public required IReadOnlyList<Government> Governments
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GovernmentTreasury? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return TotalHoldings.ValueEquals(other.TotalHoldings)
            && TotalValueUsd.ValueEquals(other.TotalValueUsd)
            && MarketCapDominance.ValueEquals(other.MarketCapDominance)
            && Governments.ValueEquals(other.Governments)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(TotalHoldings);
        hash.AddValue(TotalValueUsd);
        hash.AddValue(MarketCapDominance);
        hash.AddValue(Governments);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
