using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using CoinGecko.Core.Extensions;
using CoinGecko.Core.Models;

namespace CoinGecko.Models;

public record AttributesDataOnchainSimplePrice
{
    /// <summary>
    /// Token prices keyed by contract address
    /// </summary>
    [JsonPropertyName("token_prices")]
    public required IReadOnlyDictionary<string, string> TokenPrices
    {
        get;
        init => field = (value ?? throw new ArgumentNullException(nameof(value))).ToOrdinalDictionary();
    }

    /// <summary>
    /// Market cap in USD keyed by contract address
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("market_cap_usd")]
    public IReadOnlyDictionary<string, string>? MarketCapUsd
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// 24hr volume in USD keyed by contract address
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("h24_volume_usd")]
    public IReadOnlyDictionary<string, string>? H24VolumeUsd
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// 24hr price change percentage keyed by contract address
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("h24_price_change_percentage")]
    public IReadOnlyDictionary<string, string>? H24PriceChangePercentage
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// Total reserve in USD keyed by contract address
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("total_reserve_in_usd")]
    public IReadOnlyDictionary<string, string>? TotalReserveInUsd
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// Last trade timestamp keyed by contract address
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("last_trade_timestamp")]
    public IReadOnlyDictionary<string, string>? LastTradeTimestamp
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AttributesDataOnchainSimplePrice? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return TokenPrices.ValueEquals(other.TokenPrices)
            && MarketCapUsd.ValueEquals(other.MarketCapUsd)
            && H24VolumeUsd.ValueEquals(other.H24VolumeUsd)
            && H24PriceChangePercentage.ValueEquals(other.H24PriceChangePercentage)
            && TotalReserveInUsd.ValueEquals(other.TotalReserveInUsd)
            && LastTradeTimestamp.ValueEquals(other.LastTradeTimestamp)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(TokenPrices);
        hash.AddValue(MarketCapUsd);
        hash.AddValue(H24VolumeUsd);
        hash.AddValue(H24PriceChangePercentage);
        hash.AddValue(TotalReserveInUsd);
        hash.AddValue(LastTradeTimestamp);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
