using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using CoinGecko.Core.Extensions;
using CoinGecko.Core.Models;

namespace CoinGecko.Models;

public record PublicTreasuryEntity
{
    /// <summary>
    /// Entity name
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Entity ID
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Entity type: company or government
    /// </summary>
    [JsonPropertyName("type")]
    public required string Type
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Stock market ticker symbol
    /// </summary>
    [JsonPropertyName("symbol")]
    public required string? Symbol { get; init; }

    /// <summary>
    /// Country code
    /// </summary>
    [JsonPropertyName("country")]
    public required string Country
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Official website URL
    /// </summary>
    [JsonPropertyName("website_url")]
    public required string WebsiteUrl
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Official Twitter handle
    /// </summary>
    [JsonPropertyName("twitter_screen_name")]
    public required string TwitterScreenName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Total current value of all holdings in USD
    /// </summary>
    [JsonPropertyName("total_treasury_value_usd")]
    public required double TotalTreasuryValueUsd { get; init; }

    /// <summary>
    /// Unrealized profit and loss (current value minus total entry value)
    /// </summary>
    [JsonPropertyName("unrealized_pnl")]
    public required double UnrealizedPnl { get; init; }

    /// <summary>
    /// Market to net asset value ratio
    /// </summary>
    [JsonPropertyName("m_nav")]
    public required double MNav { get; init; }

    /// <summary>
    /// Total asset value per share in USD
    /// </summary>
    [JsonPropertyName("total_asset_value_per_share_usd")]
    public required double TotalAssetValuePerShareUsd { get; init; }

    /// <summary>
    /// List of cryptocurrency assets held by the entity
    /// </summary>
    [JsonPropertyName("holdings")]
    public required IReadOnlyList<Holding> Holdings
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(PublicTreasuryEntity? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Name.ValueEquals(other.Name)
            && Id.ValueEquals(other.Id)
            && Type.ValueEquals(other.Type)
            && Symbol.ValueEquals(other.Symbol)
            && Country.ValueEquals(other.Country)
            && WebsiteUrl.ValueEquals(other.WebsiteUrl)
            && TwitterScreenName.ValueEquals(other.TwitterScreenName)
            && TotalTreasuryValueUsd.ValueEquals(other.TotalTreasuryValueUsd)
            && UnrealizedPnl.ValueEquals(other.UnrealizedPnl)
            && MNav.ValueEquals(other.MNav)
            && TotalAssetValuePerShareUsd.ValueEquals(other.TotalAssetValuePerShareUsd)
            && Holdings.ValueEquals(other.Holdings)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Name);
        hash.AddValue(Id);
        hash.AddValue(Type);
        hash.AddValue(Symbol);
        hash.AddValue(Country);
        hash.AddValue(WebsiteUrl);
        hash.AddValue(TwitterScreenName);
        hash.AddValue(TotalTreasuryValueUsd);
        hash.AddValue(UnrealizedPnl);
        hash.AddValue(MNav);
        hash.AddValue(TotalAssetValuePerShareUsd);
        hash.AddValue(Holdings);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
