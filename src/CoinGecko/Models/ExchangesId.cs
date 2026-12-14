using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using CoinGecko.Core.Extensions;
using CoinGecko.Core.Models;

namespace CoinGecko.Models;

public record ExchangesId
{
    /// <summary>
    /// Exchange name
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Year the exchange was established
    /// </summary>
    [JsonPropertyName("year_established")]
    public required double? YearEstablished { get; init; }

    /// <summary>
    /// Country where the exchange is based
    /// </summary>
    [JsonPropertyName("country")]
    public required string? Country { get; init; }

    /// <summary>
    /// Exchange description
    /// </summary>
    [JsonPropertyName("description")]
    public required string Description
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Exchange website URL
    /// </summary>
    [JsonPropertyName("url")]
    public required string Url
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Exchange logo URL
    /// </summary>
    [JsonPropertyName("image")]
    public required string Image
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Facebook URL
    /// </summary>
    [JsonPropertyName("facebook_url")]
    public required string FacebookUrl
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Reddit URL
    /// </summary>
    [JsonPropertyName("reddit_url")]
    public required string RedditUrl
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Telegram URL
    /// </summary>
    [JsonPropertyName("telegram_url")]
    public required string TelegramUrl
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Slack URL
    /// </summary>
    [JsonPropertyName("slack_url")]
    public required string SlackUrl
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Other URL 1
    /// </summary>
    [JsonPropertyName("other_url_1")]
    public required string OtherUrl1
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Other URL 2
    /// </summary>
    [JsonPropertyName("other_url_2")]
    public required string OtherUrl2
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Twitter handle
    /// </summary>
    [JsonPropertyName("twitter_handle")]
    public required string TwitterHandle
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Whether the exchange has trading incentive
    /// </summary>
    [JsonPropertyName("has_trading_incentive")]
    public required bool HasTradingIncentive { get; init; }

    /// <summary>
    /// Whether the exchange is centralized
    /// </summary>
    [JsonPropertyName("centralized")]
    public required bool Centralized { get; init; }

    /// <summary>
    /// Public notice
    /// </summary>
    [JsonPropertyName("public_notice")]
    public required string PublicNotice
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Alert notice
    /// </summary>
    [JsonPropertyName("alert_notice")]
    public required string AlertNotice
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Exchange trust score
    /// </summary>
    [JsonPropertyName("trust_score")]
    public required double? TrustScore { get; init; }

    /// <summary>
    /// Exchange trust score rank
    /// </summary>
    [JsonPropertyName("trust_score_rank")]
    public required double? TrustScoreRank { get; init; }

    /// <summary>
    /// Number of coins listed
    /// </summary>
    [JsonPropertyName("coins")]
    public required double Coins { get; init; }

    /// <summary>
    /// Number of trading pairs
    /// </summary>
    [JsonPropertyName("pairs")]
    public required double Pairs { get; init; }

    /// <summary>
    /// Exchange 24h trading volume in BTC
    /// </summary>
    [JsonPropertyName("trade_volume_24h_btc")]
    public required double TradeVolume24HBtc { get; init; }

    /// <summary>
    /// Exchange tickers
    /// </summary>
    [JsonPropertyName("tickers")]
    public required IReadOnlyList<TickerExchangesId> Tickers
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Status updates
    /// </summary>
    [JsonPropertyName("status_updates")]
    public required IReadOnlyList<StatusUpdateExchangesId> StatusUpdates
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ExchangesId? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Name.ValueEquals(other.Name)
            && YearEstablished.ValueEquals(other.YearEstablished)
            && Country.ValueEquals(other.Country)
            && Description.ValueEquals(other.Description)
            && Url.ValueEquals(other.Url)
            && Image.ValueEquals(other.Image)
            && FacebookUrl.ValueEquals(other.FacebookUrl)
            && RedditUrl.ValueEquals(other.RedditUrl)
            && TelegramUrl.ValueEquals(other.TelegramUrl)
            && SlackUrl.ValueEquals(other.SlackUrl)
            && OtherUrl1.ValueEquals(other.OtherUrl1)
            && OtherUrl2.ValueEquals(other.OtherUrl2)
            && TwitterHandle.ValueEquals(other.TwitterHandle)
            && HasTradingIncentive.ValueEquals(other.HasTradingIncentive)
            && Centralized.ValueEquals(other.Centralized)
            && PublicNotice.ValueEquals(other.PublicNotice)
            && AlertNotice.ValueEquals(other.AlertNotice)
            && TrustScore.ValueEquals(other.TrustScore)
            && TrustScoreRank.ValueEquals(other.TrustScoreRank)
            && Coins.ValueEquals(other.Coins)
            && Pairs.ValueEquals(other.Pairs)
            && TradeVolume24HBtc.ValueEquals(other.TradeVolume24HBtc)
            && Tickers.ValueEquals(other.Tickers)
            && StatusUpdates.ValueEquals(other.StatusUpdates)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Name);
        hash.AddValue(YearEstablished);
        hash.AddValue(Country);
        hash.AddValue(Description);
        hash.AddValue(Url);
        hash.AddValue(Image);
        hash.AddValue(FacebookUrl);
        hash.AddValue(RedditUrl);
        hash.AddValue(TelegramUrl);
        hash.AddValue(SlackUrl);
        hash.AddValue(OtherUrl1);
        hash.AddValue(OtherUrl2);
        hash.AddValue(TwitterHandle);
        hash.AddValue(HasTradingIncentive);
        hash.AddValue(Centralized);
        hash.AddValue(PublicNotice);
        hash.AddValue(AlertNotice);
        hash.AddValue(TrustScore);
        hash.AddValue(TrustScoreRank);
        hash.AddValue(Coins);
        hash.AddValue(Pairs);
        hash.AddValue(TradeVolume24HBtc);
        hash.AddValue(Tickers);
        hash.AddValue(StatusUpdates);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
