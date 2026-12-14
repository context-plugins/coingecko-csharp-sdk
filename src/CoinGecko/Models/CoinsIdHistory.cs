using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using CoinGecko.Core.Extensions;
using CoinGecko.Core.Models;

namespace CoinGecko.Models;

public record CoinsIdHistory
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
    /// Coin symbol
    /// </summary>
    [JsonPropertyName("symbol")]
    public required string Symbol
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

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
    /// Localized coin names keyed by locale code
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("localization")]
    public IReadOnlyDictionary<string, string>? Localization
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// Coin image URLs
    /// </summary>
    [JsonPropertyName("image")]
    public required Image Image
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Market data at the given date
    /// </summary>
    [JsonPropertyName("market_data")]
    public required MarketData MarketData
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Community engagement data
    /// </summary>
    [JsonPropertyName("community_data")]
    public required CommunityData CommunityData
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Developer activity data
    /// </summary>
    [JsonPropertyName("developer_data")]
    public required DeveloperData DeveloperData
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Public interest statistics
    /// </summary>
    [JsonPropertyName("public_interest_stats")]
    public required PublicInterestStats PublicInterestStats
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CoinsIdHistory? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && Symbol.ValueEquals(other.Symbol)
            && Name.ValueEquals(other.Name)
            && Localization.ValueEquals(other.Localization)
            && Image.ValueEquals(other.Image)
            && MarketData.ValueEquals(other.MarketData)
            && CommunityData.ValueEquals(other.CommunityData)
            && DeveloperData.ValueEquals(other.DeveloperData)
            && PublicInterestStats.ValueEquals(other.PublicInterestStats)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Id);
        hash.AddValue(Symbol);
        hash.AddValue(Name);
        hash.AddValue(Localization);
        hash.AddValue(Image);
        hash.AddValue(MarketData);
        hash.AddValue(CommunityData);
        hash.AddValue(DeveloperData);
        hash.AddValue(PublicInterestStats);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
