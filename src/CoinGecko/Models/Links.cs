using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using CoinGecko.Core.Extensions;
using CoinGecko.Core.Models;

namespace CoinGecko.Models;

/// <summary>
/// Links
/// </summary>
public record Links
{
    /// <summary>
    /// Website URL
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("homepage")]
    public IReadOnlyList<string>? Homepage { get; init; }

    /// <summary>
    /// Whitepaper URL
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("whitepaper")]
    public string? Whitepaper { get; init; }

    /// <summary>
    /// Block explorer URL
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("blockchain_site")]
    public IReadOnlyList<string>? BlockchainSite { get; init; }

    /// <summary>
    /// Official forum URL
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("official_forum_url")]
    public IReadOnlyList<string>? OfficialForumUrl { get; init; }

    /// <summary>
    /// Chat URL
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("chat_url")]
    public IReadOnlyList<string>? ChatUrl { get; init; }

    /// <summary>
    /// Announcement URL
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("announcement_url")]
    public IReadOnlyList<string>? AnnouncementUrl { get; init; }

    /// <summary>
    /// Snapshot URL
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("snapshot_url")]
    public string? SnapshotUrl { get; init; }

    /// <summary>
    /// Twitter handle
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("twitter_screen_name")]
    public string? TwitterScreenName { get; init; }

    /// <summary>
    /// Facebook username
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("facebook_username")]
    public string? FacebookUsername { get; init; }

    /// <summary>
    /// Bitcointalk thread identifier
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("bitcointalk_thread_identifier")]
    public int? BitcointalkThreadIdentifier { get; init; }

    /// <summary>
    /// Telegram channel identifier
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("telegram_channel_identifier")]
    public string? TelegramChannelIdentifier { get; init; }

    /// <summary>
    /// Subreddit URL
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("subreddit_url")]
    public string? SubredditUrl { get; init; }

    /// <summary>
    /// Repository URL
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("repos_url")]
    public ReposUrl? ReposUrl { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Links? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Homepage.ValueEquals(other.Homepage)
            && Whitepaper.ValueEquals(other.Whitepaper)
            && BlockchainSite.ValueEquals(other.BlockchainSite)
            && OfficialForumUrl.ValueEquals(other.OfficialForumUrl)
            && ChatUrl.ValueEquals(other.ChatUrl)
            && AnnouncementUrl.ValueEquals(other.AnnouncementUrl)
            && SnapshotUrl.ValueEquals(other.SnapshotUrl)
            && TwitterScreenName.ValueEquals(other.TwitterScreenName)
            && FacebookUsername.ValueEquals(other.FacebookUsername)
            && BitcointalkThreadIdentifier.ValueEquals(other.BitcointalkThreadIdentifier)
            && TelegramChannelIdentifier.ValueEquals(other.TelegramChannelIdentifier)
            && SubredditUrl.ValueEquals(other.SubredditUrl)
            && ReposUrl.ValueEquals(other.ReposUrl)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Homepage);
        hash.AddValue(Whitepaper);
        hash.AddValue(BlockchainSite);
        hash.AddValue(OfficialForumUrl);
        hash.AddValue(ChatUrl);
        hash.AddValue(AnnouncementUrl);
        hash.AddValue(SnapshotUrl);
        hash.AddValue(TwitterScreenName);
        hash.AddValue(FacebookUsername);
        hash.AddValue(BitcointalkThreadIdentifier);
        hash.AddValue(TelegramChannelIdentifier);
        hash.AddValue(SubredditUrl);
        hash.AddValue(ReposUrl);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
