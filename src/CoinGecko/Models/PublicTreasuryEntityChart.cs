using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using CoinGecko.Core.Extensions;
using CoinGecko.Core.Models;

namespace CoinGecko.Models;

public record PublicTreasuryEntityChart
{
    /// <summary>
    /// Historical holdings data as [timestamp, amount] pairs
    /// </summary>
    [JsonPropertyName("holdings")]
    public required IReadOnlyList<IReadOnlyList<double>> Holdings
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Historical holdings value in USD as [timestamp, value_usd] pairs
    /// </summary>
    [JsonPropertyName("holding_value_in_usd")]
    public required IReadOnlyList<IReadOnlyList<double>> HoldingValueInUsd
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(PublicTreasuryEntityChart? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Holdings.ValueEquals(other.Holdings)
            && HoldingValueInUsd.ValueEquals(other.HoldingValueInUsd)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Holdings);
        hash.AddValue(HoldingValueInUsd);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
