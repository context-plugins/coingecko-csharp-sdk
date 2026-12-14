using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using CoinGecko.Core.Extensions;
using CoinGecko.Core.Models;

namespace CoinGecko.Models;

public record CompanyTreasury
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
    /// List of companies holding crypto
    /// </summary>
    [JsonPropertyName("companies")]
    public required IReadOnlyList<Company> Companies
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CompanyTreasury? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return TotalHoldings.ValueEquals(other.TotalHoldings)
            && TotalValueUsd.ValueEquals(other.TotalValueUsd)
            && MarketCapDominance.ValueEquals(other.MarketCapDominance)
            && Companies.ValueEquals(other.Companies)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(TotalHoldings);
        hash.AddValue(TotalValueUsd);
        hash.AddValue(MarketCapDominance);
        hash.AddValue(Companies);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
