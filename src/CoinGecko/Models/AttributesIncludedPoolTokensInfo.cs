using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using CoinGecko.Core.Extensions;
using CoinGecko.Core.Models;

namespace CoinGecko.Models;

public record AttributesIncludedPoolTokensInfo
{
    /// <summary>
    /// Base token contract address
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("base_token_address")]
    public string? BaseTokenAddress { get; init; }

    /// <summary>
    /// Quote token contract address
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("quote_token_address")]
    public string? QuoteTokenAddress { get; init; }

    /// <summary>
    /// Quote token contract addresses, present for pools with more than 2 tokens
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("quote_token_addresses")]
    public IReadOnlyList<string>? QuoteTokenAddresses { get; init; }

    /// <summary>
    /// GeckoTerminal community positive sentiment vote percentage
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sentiment_vote_positive_percentage")]
    public double? SentimentVotePositivePercentage { get; init; }

    /// <summary>
    /// GeckoTerminal community negative sentiment vote percentage
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sentiment_vote_negative_percentage")]
    public double? SentimentVoteNegativePercentage { get; init; }

    /// <summary>
    /// GeckoTerminal community suspicious reports count
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("community_sus_report")]
    public int? CommunitySusReport { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AttributesIncludedPoolTokensInfo? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return BaseTokenAddress.ValueEquals(other.BaseTokenAddress)
            && QuoteTokenAddress.ValueEquals(other.QuoteTokenAddress)
            && QuoteTokenAddresses.ValueEquals(other.QuoteTokenAddresses)
            && SentimentVotePositivePercentage.ValueEquals(other.SentimentVotePositivePercentage)
            && SentimentVoteNegativePercentage.ValueEquals(other.SentimentVoteNegativePercentage)
            && CommunitySusReport.ValueEquals(other.CommunitySusReport)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(BaseTokenAddress);
        hash.AddValue(QuoteTokenAddress);
        hash.AddValue(QuoteTokenAddresses);
        hash.AddValue(SentimentVotePositivePercentage);
        hash.AddValue(SentimentVoteNegativePercentage);
        hash.AddValue(CommunitySusReport);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
