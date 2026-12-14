using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using CoinGecko.Core.Extensions;
using CoinGecko.Core.Models;

namespace CoinGecko.Models;

public record CoinsId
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
    /// Coin web slug
    /// </summary>
    [JsonPropertyName("web_slug")]
    public required string WebSlug
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Coin asset platform ID
    /// </summary>
    [JsonPropertyName("asset_platform_id")]
    public required string? AssetPlatformId { get; init; }

    /// <summary>
    /// Coin asset platform and contract address
    /// </summary>
    [JsonPropertyName("platforms")]
    public required IReadOnlyDictionary<string, string> Platforms
    {
        get;
        init => field = (value ?? throw new ArgumentNullException(nameof(value))).ToOrdinalDictionary();
    }

    /// <summary>
    /// Detailed coin asset platform and contract address
    /// </summary>
    [JsonPropertyName("detail_platforms")]
    public required IReadOnlyDictionary<string, DetailPlatformsCoinsId> DetailPlatforms
    {
        get;
        init => field = (value ?? throw new ArgumentNullException(nameof(value))).ToOrdinalDictionary();
    }

    /// <summary>
    /// Blockchain block time in minutes
    /// </summary>
    [JsonPropertyName("block_time_in_minutes")]
    public required double BlockTimeInMinutes { get; init; }

    /// <summary>
    /// Blockchain hashing algorithm
    /// </summary>
    [JsonPropertyName("hashing_algorithm")]
    public required string? HashingAlgorithm { get; init; }

    /// <summary>
    /// Coin categories
    /// </summary>
    [JsonPropertyName("categories")]
    public required IReadOnlyList<string> Categories
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Detailed coin categories
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("categories_details")]
    public IReadOnlyList<CategoriesDetail>? CategoriesDetails { get; init; }

    /// <summary>
    /// Preview listing coin
    /// </summary>
    [JsonPropertyName("preview_listing")]
    public required bool PreviewListing { get; init; }

    /// <summary>
    /// Public notice
    /// </summary>
    [JsonPropertyName("public_notice")]
    public required string? PublicNotice { get; init; }

    /// <summary>
    /// Additional notices
    /// </summary>
    [JsonPropertyName("additional_notices")]
    public required IReadOnlyList<string> AdditionalNotices
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Whether detailed supply breakdown data is available via /coins/supply_breakdown
    /// </summary>
    [JsonPropertyName("has_supply_breakdown")]
    public required bool HasSupplyBreakdown { get; init; }

    /// <summary>
    /// Coin name localization
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("localization")]
    public IReadOnlyDictionary<string, string>? Localization
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// Coin description
    /// </summary>
    [JsonPropertyName("description")]
    public required IReadOnlyDictionary<string, string> Description
    {
        get;
        init => field = (value ?? throw new ArgumentNullException(nameof(value))).ToOrdinalDictionary();
    }

    /// <summary>
    /// Links
    /// </summary>
    [JsonPropertyName("links")]
    public required Links Links
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Coin image URL
    /// </summary>
    [JsonPropertyName("image")]
    public required ImageWithLarge Image
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Country of origin
    /// </summary>
    [JsonPropertyName("country_origin")]
    public required string CountryOrigin
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Genesis date
    /// </summary>
    [JsonPropertyName("genesis_date")]
    public required string? GenesisDate { get; init; }

    /// <summary>
    /// Sentiment votes up percentage
    /// </summary>
    [JsonPropertyName("sentiment_votes_up_percentage")]
    public required double? SentimentVotesUpPercentage { get; init; }

    /// <summary>
    /// Sentiment votes down percentage
    /// </summary>
    [JsonPropertyName("sentiment_votes_down_percentage")]
    public required double? SentimentVotesDownPercentage { get; init; }

    /// <summary>
    /// ICO data
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ico_data")]
    public IcoData? IcoData { get; init; }

    /// <summary>
    /// Number of users watching this coin in portfolio
    /// </summary>
    [JsonPropertyName("watchlist_portfolio_users")]
    public required double WatchlistPortfolioUsers { get; init; }

    /// <summary>
    /// Market cap rank
    /// </summary>
    [JsonPropertyName("market_cap_rank")]
    public required int? MarketCapRank { get; init; }

    /// <summary>
    /// Market cap rank including rehypothecated tokens
    /// </summary>
    [JsonPropertyName("market_cap_rank_with_rehypothecated")]
    public required int? MarketCapRankWithRehypothecated { get; init; }

    /// <summary>
    /// Market data
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("market_data")]
    public MarketDataWithTotalValueLocked? MarketData { get; init; }

    /// <summary>
    /// Community data
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("community_data")]
    public CommunityDataWithTelegramChannelUserCount? CommunityData { get; init; }

    /// <summary>
    /// Developer data
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("developer_data")]
    public DeveloperDataWithLast4WeeksCommitActivitySeries? DeveloperData { get; init; }

    /// <summary>
    /// Status updates
    /// </summary>
    [JsonPropertyName("status_updates")]
    public required IReadOnlyList<StatusUpdate> StatusUpdates
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Last updated timestamp
    /// </summary>
    [JsonPropertyName("last_updated")]
    public required string LastUpdated
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Tickers
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tickers")]
    public IReadOnlyList<TickerWithoutCostToMoveUpUsd>? Tickers { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CoinsId? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && Symbol.ValueEquals(other.Symbol)
            && Name.ValueEquals(other.Name)
            && WebSlug.ValueEquals(other.WebSlug)
            && AssetPlatformId.ValueEquals(other.AssetPlatformId)
            && Platforms.ValueEquals(other.Platforms)
            && DetailPlatforms.ValueEquals(other.DetailPlatforms)
            && BlockTimeInMinutes.ValueEquals(other.BlockTimeInMinutes)
            && HashingAlgorithm.ValueEquals(other.HashingAlgorithm)
            && Categories.ValueEquals(other.Categories)
            && CategoriesDetails.ValueEquals(other.CategoriesDetails)
            && PreviewListing.ValueEquals(other.PreviewListing)
            && PublicNotice.ValueEquals(other.PublicNotice)
            && AdditionalNotices.ValueEquals(other.AdditionalNotices)
            && HasSupplyBreakdown.ValueEquals(other.HasSupplyBreakdown)
            && Localization.ValueEquals(other.Localization)
            && Description.ValueEquals(other.Description)
            && Links.ValueEquals(other.Links)
            && Image.ValueEquals(other.Image)
            && CountryOrigin.ValueEquals(other.CountryOrigin)
            && GenesisDate.ValueEquals(other.GenesisDate)
            && SentimentVotesUpPercentage.ValueEquals(other.SentimentVotesUpPercentage)
            && SentimentVotesDownPercentage.ValueEquals(other.SentimentVotesDownPercentage)
            && IcoData.ValueEquals(other.IcoData)
            && WatchlistPortfolioUsers.ValueEquals(other.WatchlistPortfolioUsers)
            && MarketCapRank.ValueEquals(other.MarketCapRank)
            && MarketCapRankWithRehypothecated.ValueEquals(other.MarketCapRankWithRehypothecated)
            && MarketData.ValueEquals(other.MarketData)
            && CommunityData.ValueEquals(other.CommunityData)
            && DeveloperData.ValueEquals(other.DeveloperData)
            && StatusUpdates.ValueEquals(other.StatusUpdates)
            && LastUpdated.ValueEquals(other.LastUpdated)
            && Tickers.ValueEquals(other.Tickers)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Id);
        hash.AddValue(Symbol);
        hash.AddValue(Name);
        hash.AddValue(WebSlug);
        hash.AddValue(AssetPlatformId);
        hash.AddValue(Platforms);
        hash.AddValue(DetailPlatforms);
        hash.AddValue(BlockTimeInMinutes);
        hash.AddValue(HashingAlgorithm);
        hash.AddValue(Categories);
        hash.AddValue(CategoriesDetails);
        hash.AddValue(PreviewListing);
        hash.AddValue(PublicNotice);
        hash.AddValue(AdditionalNotices);
        hash.AddValue(HasSupplyBreakdown);
        hash.AddValue(Localization);
        hash.AddValue(Description);
        hash.AddValue(Links);
        hash.AddValue(Image);
        hash.AddValue(CountryOrigin);
        hash.AddValue(GenesisDate);
        hash.AddValue(SentimentVotesUpPercentage);
        hash.AddValue(SentimentVotesDownPercentage);
        hash.AddValue(IcoData);
        hash.AddValue(WatchlistPortfolioUsers);
        hash.AddValue(MarketCapRank);
        hash.AddValue(MarketCapRankWithRehypothecated);
        hash.AddValue(MarketData);
        hash.AddValue(CommunityData);
        hash.AddValue(DeveloperData);
        hash.AddValue(StatusUpdates);
        hash.AddValue(LastUpdated);
        hash.AddValue(Tickers);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
