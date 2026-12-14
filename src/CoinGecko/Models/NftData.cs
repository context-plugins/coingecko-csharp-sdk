using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using CoinGecko.Core.Extensions;
using CoinGecko.Core.Models;

namespace CoinGecko.Models;

public record NftData
{
    /// <summary>
    /// NFT collection ID
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// NFT collection web slug
    /// </summary>
    [JsonPropertyName("web_slug")]
    public required string WebSlug
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// NFT collection contract address
    /// </summary>
    [JsonPropertyName("contract_address")]
    public required string ContractAddress
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// NFT collection asset platform ID
    /// </summary>
    [JsonPropertyName("asset_platform_id")]
    public required string AssetPlatformId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// NFT collection name
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// NFT collection symbol
    /// </summary>
    [JsonPropertyName("symbol")]
    public required string Symbol
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// NFT collection image URLs
    /// </summary>
    [JsonPropertyName("image")]
    public required ImageNftData Image
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// NFT collection banner image URL
    /// </summary>
    [JsonPropertyName("banner_image")]
    public required string BannerImage
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// NFT collection description
    /// </summary>
    [JsonPropertyName("description")]
    public required string Description
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// NFT collection native currency
    /// </summary>
    [JsonPropertyName("native_currency")]
    public required string NativeCurrency
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// NFT collection native currency symbol
    /// </summary>
    [JsonPropertyName("native_currency_symbol")]
    public required string NativeCurrencySymbol
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// NFT collection market cap rank
    /// </summary>
    [JsonPropertyName("market_cap_rank")]
    public required int? MarketCapRank { get; init; }

    /// <summary>
    /// NFT collection floor price
    /// </summary>
    [JsonPropertyName("floor_price")]
    public required FloorPrice FloorPrice
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// NFT collection market cap
    /// </summary>
    [JsonPropertyName("market_cap")]
    public required MarketCap MarketCap
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// NFT collection volume in 24 hours
    /// </summary>
    [JsonPropertyName("volume_24h")]
    public required Volume24H Volume24H
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// NFT collection floor price in USD 24 hours percentage change
    /// </summary>
    [JsonPropertyName("floor_price_in_usd_24h_percentage_change")]
    public required double FloorPriceInUsd24HPercentageChange { get; init; }

    /// <summary>
    /// NFT collection floor price 24 hours percentage change
    /// </summary>
    [JsonPropertyName("floor_price_24h_percentage_change")]
    public required FloorPrice24HPercentageChange FloorPrice24HPercentageChange
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// NFT collection market cap 24 hours percentage change
    /// </summary>
    [JsonPropertyName("market_cap_24h_percentage_change")]
    public required MarketCap24HPercentageChange MarketCap24HPercentageChange
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// NFT collection volume in 24 hours percentage change
    /// </summary>
    [JsonPropertyName("volume_24h_percentage_change")]
    public required Volume24HPercentageChange Volume24HPercentageChange
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Number of unique addresses owning the NFTs
    /// </summary>
    [JsonPropertyName("number_of_unique_addresses")]
    public required double NumberOfUniqueAddresses { get; init; }

    /// <summary>
    /// Number of unique addresses 24 hours percentage change
    /// </summary>
    [JsonPropertyName("number_of_unique_addresses_24h_percentage_change")]
    public required double NumberOfUniqueAddresses24HPercentageChange { get; init; }

    /// <summary>
    /// NFT collection volume in USD 24 hours percentage change
    /// </summary>
    [JsonPropertyName("volume_in_usd_24h_percentage_change")]
    public required double VolumeInUsd24HPercentageChange { get; init; }

    /// <summary>
    /// NFT collection total supply
    /// </summary>
    [JsonPropertyName("total_supply")]
    public required double TotalSupply { get; init; }

    /// <summary>
    /// NFT collection one day sales
    /// </summary>
    [JsonPropertyName("one_day_sales")]
    public required double? OneDaySales { get; init; }

    /// <summary>
    /// NFT collection one day sales 24 hours percentage change
    /// </summary>
    [JsonPropertyName("one_day_sales_24h_percentage_change")]
    public required double OneDaySales24HPercentageChange { get; init; }

    /// <summary>
    /// NFT collection one day average sale price
    /// </summary>
    [JsonPropertyName("one_day_average_sale_price")]
    public required double? OneDayAverageSalePrice { get; init; }

    /// <summary>
    /// NFT collection one day average sale price 24 hours percentage change
    /// </summary>
    [JsonPropertyName("one_day_average_sale_price_24h_percentage_change")]
    public required double OneDayAverageSalePrice24HPercentageChange { get; init; }

    /// <summary>
    /// NFT collection links
    /// </summary>
    [JsonPropertyName("links")]
    public required LinksNftData Links
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// NFT collection floor price 7 days percentage change
    /// </summary>
    [JsonPropertyName("floor_price_7d_percentage_change")]
    public required FloorPrice7DPercentageChange FloorPrice7DPercentageChange
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// NFT collection floor price 14 days percentage change
    /// </summary>
    [JsonPropertyName("floor_price_14d_percentage_change")]
    public required FloorPrice14DPercentageChange FloorPrice14DPercentageChange
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// NFT collection floor price 30 days percentage change
    /// </summary>
    [JsonPropertyName("floor_price_30d_percentage_change")]
    public required FloorPrice30DPercentageChange FloorPrice30DPercentageChange
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// NFT collection floor price 60 days percentage change
    /// </summary>
    [JsonPropertyName("floor_price_60d_percentage_change")]
    public required FloorPrice60DPercentageChange FloorPrice60DPercentageChange
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// NFT collection floor price 1 year percentage change
    /// </summary>
    [JsonPropertyName("floor_price_1y_percentage_change")]
    public required FloorPrice1YPercentageChange FloorPrice1YPercentageChange
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// NFT collection block explorer links
    /// </summary>
    [JsonPropertyName("explorers")]
    public required IReadOnlyList<Explorer> Explorers
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// NFT collection user favorites count
    /// </summary>
    [JsonPropertyName("user_favorites_count")]
    public required int UserFavoritesCount { get; init; }

    /// <summary>
    /// NFT collection all time highs
    /// </summary>
    [JsonPropertyName("ath")]
    public required Ath Ath
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// NFT collection all time highs change percentage
    /// </summary>
    [JsonPropertyName("ath_change_percentage")]
    public required AthChangePercentage AthChangePercentage
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// NFT collection all time highs date
    /// </summary>
    [JsonPropertyName("ath_date")]
    public required AthDate AthDate
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(NftData? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && WebSlug.ValueEquals(other.WebSlug)
            && ContractAddress.ValueEquals(other.ContractAddress)
            && AssetPlatformId.ValueEquals(other.AssetPlatformId)
            && Name.ValueEquals(other.Name)
            && Symbol.ValueEquals(other.Symbol)
            && Image.ValueEquals(other.Image)
            && BannerImage.ValueEquals(other.BannerImage)
            && Description.ValueEquals(other.Description)
            && NativeCurrency.ValueEquals(other.NativeCurrency)
            && NativeCurrencySymbol.ValueEquals(other.NativeCurrencySymbol)
            && MarketCapRank.ValueEquals(other.MarketCapRank)
            && FloorPrice.ValueEquals(other.FloorPrice)
            && MarketCap.ValueEquals(other.MarketCap)
            && Volume24H.ValueEquals(other.Volume24H)
            && FloorPriceInUsd24HPercentageChange.ValueEquals(other.FloorPriceInUsd24HPercentageChange)
            && FloorPrice24HPercentageChange.ValueEquals(other.FloorPrice24HPercentageChange)
            && MarketCap24HPercentageChange.ValueEquals(other.MarketCap24HPercentageChange)
            && Volume24HPercentageChange.ValueEquals(other.Volume24HPercentageChange)
            && NumberOfUniqueAddresses.ValueEquals(other.NumberOfUniqueAddresses)
            && NumberOfUniqueAddresses24HPercentageChange.ValueEquals(other.NumberOfUniqueAddresses24HPercentageChange)
            && VolumeInUsd24HPercentageChange.ValueEquals(other.VolumeInUsd24HPercentageChange)
            && TotalSupply.ValueEquals(other.TotalSupply)
            && OneDaySales.ValueEquals(other.OneDaySales)
            && OneDaySales24HPercentageChange.ValueEquals(other.OneDaySales24HPercentageChange)
            && OneDayAverageSalePrice.ValueEquals(other.OneDayAverageSalePrice)
            && OneDayAverageSalePrice24HPercentageChange.ValueEquals(other.OneDayAverageSalePrice24HPercentageChange)
            && Links.ValueEquals(other.Links)
            && FloorPrice7DPercentageChange.ValueEquals(other.FloorPrice7DPercentageChange)
            && FloorPrice14DPercentageChange.ValueEquals(other.FloorPrice14DPercentageChange)
            && FloorPrice30DPercentageChange.ValueEquals(other.FloorPrice30DPercentageChange)
            && FloorPrice60DPercentageChange.ValueEquals(other.FloorPrice60DPercentageChange)
            && FloorPrice1YPercentageChange.ValueEquals(other.FloorPrice1YPercentageChange)
            && Explorers.ValueEquals(other.Explorers)
            && UserFavoritesCount.ValueEquals(other.UserFavoritesCount)
            && Ath.ValueEquals(other.Ath)
            && AthChangePercentage.ValueEquals(other.AthChangePercentage)
            && AthDate.ValueEquals(other.AthDate)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Id);
        hash.AddValue(WebSlug);
        hash.AddValue(ContractAddress);
        hash.AddValue(AssetPlatformId);
        hash.AddValue(Name);
        hash.AddValue(Symbol);
        hash.AddValue(Image);
        hash.AddValue(BannerImage);
        hash.AddValue(Description);
        hash.AddValue(NativeCurrency);
        hash.AddValue(NativeCurrencySymbol);
        hash.AddValue(MarketCapRank);
        hash.AddValue(FloorPrice);
        hash.AddValue(MarketCap);
        hash.AddValue(Volume24H);
        hash.AddValue(FloorPriceInUsd24HPercentageChange);
        hash.AddValue(FloorPrice24HPercentageChange);
        hash.AddValue(MarketCap24HPercentageChange);
        hash.AddValue(Volume24HPercentageChange);
        hash.AddValue(NumberOfUniqueAddresses);
        hash.AddValue(NumberOfUniqueAddresses24HPercentageChange);
        hash.AddValue(VolumeInUsd24HPercentageChange);
        hash.AddValue(TotalSupply);
        hash.AddValue(OneDaySales);
        hash.AddValue(OneDaySales24HPercentageChange);
        hash.AddValue(OneDayAverageSalePrice);
        hash.AddValue(OneDayAverageSalePrice24HPercentageChange);
        hash.AddValue(Links);
        hash.AddValue(FloorPrice7DPercentageChange);
        hash.AddValue(FloorPrice14DPercentageChange);
        hash.AddValue(FloorPrice30DPercentageChange);
        hash.AddValue(FloorPrice60DPercentageChange);
        hash.AddValue(FloorPrice1YPercentageChange);
        hash.AddValue(Explorers);
        hash.AddValue(UserFavoritesCount);
        hash.AddValue(Ath);
        hash.AddValue(AthChangePercentage);
        hash.AddValue(AthDate);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
