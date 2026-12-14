using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using CoinGecko.Core.Extensions;
using CoinGecko.Core.Models;

namespace CoinGecko.Models;

/// <summary>
/// Market data
/// </summary>
public record MarketDataWithTotalValueLocked
{
    /// <summary>
    /// Current price in target currency
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("current_price")]
    public IReadOnlyDictionary<string, double>? CurrentPrice
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// Total value locked
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("total_value_locked")]
    public double? TotalValueLocked { get; init; }

    /// <summary>
    /// Market cap to TVL ratio
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("mcap_to_tvl_ratio")]
    public double? McapToTvlRatio { get; init; }

    /// <summary>
    /// FDV to TVL ratio
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("fdv_to_tvl_ratio")]
    public double? FdvToTvlRatio { get; init; }

    /// <summary>
    /// Return on investment
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("roi")]
    public Roi? Roi { get; init; }

    /// <summary>
    /// All-time high in target currency
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ath")]
    public IReadOnlyDictionary<string, double>? Ath
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// All-time high change percentage
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ath_change_percentage")]
    public IReadOnlyDictionary<string, double>? AthChangePercentage
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// All-time high date
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ath_date")]
    public IReadOnlyDictionary<string, string>? AthDate
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// All-time low in target currency
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("atl")]
    public IReadOnlyDictionary<string, double>? Atl
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// All-time low change percentage
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("atl_change_percentage")]
    public IReadOnlyDictionary<string, double>? AtlChangePercentage
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// All-time low date
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("atl_date")]
    public IReadOnlyDictionary<string, string>? AtlDate
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// Market cap in target currency
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("market_cap")]
    public IReadOnlyDictionary<string, double>? MarketCap
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// Fully diluted valuation in target currency
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("fully_diluted_valuation")]
    public IReadOnlyDictionary<string, double>? FullyDilutedValuation
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// Market cap to FDV ratio
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("market_cap_fdv_ratio")]
    public double? MarketCapFdvRatio { get; init; }

    /// <summary>
    /// Market cap rank
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("market_cap_rank")]
    public int? MarketCapRank { get; init; }

    /// <summary>
    /// Outstanding token value in USD
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("outstanding_token_value_usd")]
    public double? OutstandingTokenValueUsd { get; init; }

    /// <summary>
    /// Market cap rank including rehypothecated tokens
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("market_cap_rank_with_rehypothecated")]
    public int? MarketCapRankWithRehypothecated { get; init; }

    /// <summary>
    /// Total trading volume in target currency
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("total_volume")]
    public IReadOnlyDictionary<string, double>? TotalVolume
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// 24h price high in target currency
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("high_24h")]
    public IReadOnlyDictionary<string, double>? High24H
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// 24h price low in target currency
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("low_24h")]
    public IReadOnlyDictionary<string, double>? Low24H
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// 24h price change in target currency
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("price_change_24h")]
    public double? PriceChange24H { get; init; }

    /// <summary>
    /// 24h price change percentage
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("price_change_percentage_24h")]
    public double? PriceChangePercentage24H { get; init; }

    /// <summary>
    /// 7d price change percentage
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("price_change_percentage_7d")]
    public double? PriceChangePercentage7D { get; init; }

    /// <summary>
    /// 14d price change percentage
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("price_change_percentage_14d")]
    public double? PriceChangePercentage14D { get; init; }

    /// <summary>
    /// 30d price change percentage
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("price_change_percentage_30d")]
    public double? PriceChangePercentage30D { get; init; }

    /// <summary>
    /// 60d price change percentage
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("price_change_percentage_60d")]
    public double? PriceChangePercentage60D { get; init; }

    /// <summary>
    /// 200d price change percentage
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("price_change_percentage_200d")]
    public double? PriceChangePercentage200D { get; init; }

    /// <summary>
    /// 1y price change percentage
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("price_change_percentage_1y")]
    public double? PriceChangePercentage1Y { get; init; }

    /// <summary>
    /// 24h market cap change in target currency
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("market_cap_change_24h")]
    public double? MarketCapChange24H { get; init; }

    /// <summary>
    /// 24h market cap change percentage
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("market_cap_change_percentage_24h")]
    public double? MarketCapChangePercentage24H { get; init; }

    /// <summary>
    /// 24h price change in target currency
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("price_change_24h_in_currency")]
    public IReadOnlyDictionary<string, double>? PriceChange24HInCurrency
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// 1h price change percentage per currency
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("price_change_percentage_1h_in_currency")]
    public IReadOnlyDictionary<string, double>? PriceChangePercentage1HInCurrency
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// 24h price change percentage per currency
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("price_change_percentage_24h_in_currency")]
    public IReadOnlyDictionary<string, double>? PriceChangePercentage24HInCurrency
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// 7d price change percentage per currency
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("price_change_percentage_7d_in_currency")]
    public IReadOnlyDictionary<string, double>? PriceChangePercentage7DInCurrency
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// 14d price change percentage per currency
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("price_change_percentage_14d_in_currency")]
    public IReadOnlyDictionary<string, double>? PriceChangePercentage14DInCurrency
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// 30d price change percentage per currency
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("price_change_percentage_30d_in_currency")]
    public IReadOnlyDictionary<string, double>? PriceChangePercentage30DInCurrency
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// 60d price change percentage per currency
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("price_change_percentage_60d_in_currency")]
    public IReadOnlyDictionary<string, double>? PriceChangePercentage60DInCurrency
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// 200d price change percentage per currency
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("price_change_percentage_200d_in_currency")]
    public IReadOnlyDictionary<string, double>? PriceChangePercentage200DInCurrency
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// 1y price change percentage per currency
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("price_change_percentage_1y_in_currency")]
    public IReadOnlyDictionary<string, double>? PriceChangePercentage1YInCurrency
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// 24h market cap change in target currency
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("market_cap_change_24h_in_currency")]
    public IReadOnlyDictionary<string, double>? MarketCapChange24HInCurrency
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// 24h market cap change percentage per currency
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("market_cap_change_percentage_24h_in_currency")]
    public IReadOnlyDictionary<string, double>? MarketCapChangePercentage24HInCurrency
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// Total supply
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("total_supply")]
    public double? TotalSupply { get; init; }

    /// <summary>
    /// Max supply
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("max_supply")]
    public double? MaxSupply { get; init; }

    /// <summary>
    /// Max supply infinite
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("max_supply_infinite")]
    public bool? MaxSupplyInfinite { get; init; }

    /// <summary>
    /// Circulating supply
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("circulating_supply")]
    public double? CirculatingSupply { get; init; }

    /// <summary>
    /// Tokens outstanding in the market
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("outstanding_supply")]
    public double? OutstandingSupply { get; init; }

    /// <summary>
    /// Market data last updated timestamp
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("last_updated")]
    public string? LastUpdated { get; init; }

    /// <summary>
    /// Sparkline 7-day price data
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sparkline_7d")]
    public IReadOnlyList<double>? Sparkline7D { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(MarketDataWithTotalValueLocked? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return CurrentPrice.ValueEquals(other.CurrentPrice)
            && TotalValueLocked.ValueEquals(other.TotalValueLocked)
            && McapToTvlRatio.ValueEquals(other.McapToTvlRatio)
            && FdvToTvlRatio.ValueEquals(other.FdvToTvlRatio)
            && Roi.ValueEquals(other.Roi)
            && Ath.ValueEquals(other.Ath)
            && AthChangePercentage.ValueEquals(other.AthChangePercentage)
            && AthDate.ValueEquals(other.AthDate)
            && Atl.ValueEquals(other.Atl)
            && AtlChangePercentage.ValueEquals(other.AtlChangePercentage)
            && AtlDate.ValueEquals(other.AtlDate)
            && MarketCap.ValueEquals(other.MarketCap)
            && FullyDilutedValuation.ValueEquals(other.FullyDilutedValuation)
            && MarketCapFdvRatio.ValueEquals(other.MarketCapFdvRatio)
            && MarketCapRank.ValueEquals(other.MarketCapRank)
            && OutstandingTokenValueUsd.ValueEquals(other.OutstandingTokenValueUsd)
            && MarketCapRankWithRehypothecated.ValueEquals(other.MarketCapRankWithRehypothecated)
            && TotalVolume.ValueEquals(other.TotalVolume)
            && High24H.ValueEquals(other.High24H)
            && Low24H.ValueEquals(other.Low24H)
            && PriceChange24H.ValueEquals(other.PriceChange24H)
            && PriceChangePercentage24H.ValueEquals(other.PriceChangePercentage24H)
            && PriceChangePercentage7D.ValueEquals(other.PriceChangePercentage7D)
            && PriceChangePercentage14D.ValueEquals(other.PriceChangePercentage14D)
            && PriceChangePercentage30D.ValueEquals(other.PriceChangePercentage30D)
            && PriceChangePercentage60D.ValueEquals(other.PriceChangePercentage60D)
            && PriceChangePercentage200D.ValueEquals(other.PriceChangePercentage200D)
            && PriceChangePercentage1Y.ValueEquals(other.PriceChangePercentage1Y)
            && MarketCapChange24H.ValueEquals(other.MarketCapChange24H)
            && MarketCapChangePercentage24H.ValueEquals(other.MarketCapChangePercentage24H)
            && PriceChange24HInCurrency.ValueEquals(other.PriceChange24HInCurrency)
            && PriceChangePercentage1HInCurrency.ValueEquals(other.PriceChangePercentage1HInCurrency)
            && PriceChangePercentage24HInCurrency.ValueEquals(other.PriceChangePercentage24HInCurrency)
            && PriceChangePercentage7DInCurrency.ValueEquals(other.PriceChangePercentage7DInCurrency)
            && PriceChangePercentage14DInCurrency.ValueEquals(other.PriceChangePercentage14DInCurrency)
            && PriceChangePercentage30DInCurrency.ValueEquals(other.PriceChangePercentage30DInCurrency)
            && PriceChangePercentage60DInCurrency.ValueEquals(other.PriceChangePercentage60DInCurrency)
            && PriceChangePercentage200DInCurrency.ValueEquals(other.PriceChangePercentage200DInCurrency)
            && PriceChangePercentage1YInCurrency.ValueEquals(other.PriceChangePercentage1YInCurrency)
            && MarketCapChange24HInCurrency.ValueEquals(other.MarketCapChange24HInCurrency)
            && MarketCapChangePercentage24HInCurrency.ValueEquals(other.MarketCapChangePercentage24HInCurrency)
            && TotalSupply.ValueEquals(other.TotalSupply)
            && MaxSupply.ValueEquals(other.MaxSupply)
            && MaxSupplyInfinite.ValueEquals(other.MaxSupplyInfinite)
            && CirculatingSupply.ValueEquals(other.CirculatingSupply)
            && OutstandingSupply.ValueEquals(other.OutstandingSupply)
            && LastUpdated.ValueEquals(other.LastUpdated)
            && Sparkline7D.ValueEquals(other.Sparkline7D)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(CurrentPrice);
        hash.AddValue(TotalValueLocked);
        hash.AddValue(McapToTvlRatio);
        hash.AddValue(FdvToTvlRatio);
        hash.AddValue(Roi);
        hash.AddValue(Ath);
        hash.AddValue(AthChangePercentage);
        hash.AddValue(AthDate);
        hash.AddValue(Atl);
        hash.AddValue(AtlChangePercentage);
        hash.AddValue(AtlDate);
        hash.AddValue(MarketCap);
        hash.AddValue(FullyDilutedValuation);
        hash.AddValue(MarketCapFdvRatio);
        hash.AddValue(MarketCapRank);
        hash.AddValue(OutstandingTokenValueUsd);
        hash.AddValue(MarketCapRankWithRehypothecated);
        hash.AddValue(TotalVolume);
        hash.AddValue(High24H);
        hash.AddValue(Low24H);
        hash.AddValue(PriceChange24H);
        hash.AddValue(PriceChangePercentage24H);
        hash.AddValue(PriceChangePercentage7D);
        hash.AddValue(PriceChangePercentage14D);
        hash.AddValue(PriceChangePercentage30D);
        hash.AddValue(PriceChangePercentage60D);
        hash.AddValue(PriceChangePercentage200D);
        hash.AddValue(PriceChangePercentage1Y);
        hash.AddValue(MarketCapChange24H);
        hash.AddValue(MarketCapChangePercentage24H);
        hash.AddValue(PriceChange24HInCurrency);
        hash.AddValue(PriceChangePercentage1HInCurrency);
        hash.AddValue(PriceChangePercentage24HInCurrency);
        hash.AddValue(PriceChangePercentage7DInCurrency);
        hash.AddValue(PriceChangePercentage14DInCurrency);
        hash.AddValue(PriceChangePercentage30DInCurrency);
        hash.AddValue(PriceChangePercentage60DInCurrency);
        hash.AddValue(PriceChangePercentage200DInCurrency);
        hash.AddValue(PriceChangePercentage1YInCurrency);
        hash.AddValue(MarketCapChange24HInCurrency);
        hash.AddValue(MarketCapChangePercentage24HInCurrency);
        hash.AddValue(TotalSupply);
        hash.AddValue(MaxSupply);
        hash.AddValue(MaxSupplyInfinite);
        hash.AddValue(CirculatingSupply);
        hash.AddValue(OutstandingSupply);
        hash.AddValue(LastUpdated);
        hash.AddValue(Sparkline7D);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
