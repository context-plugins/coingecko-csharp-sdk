using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using CoinGecko.Core.Extensions;
using CoinGecko.Core.Models;

namespace CoinGecko.Models;

public record TokenLists
{
    /// <summary>
    /// Token list name
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Token list logo URL
    /// </summary>
    [JsonPropertyName("logoURI")]
    public required string LogoUri
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Token list keywords
    /// </summary>
    [JsonPropertyName("keywords")]
    public required IReadOnlyList<string> Keywords
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Token list generation timestamp
    /// </summary>
    [JsonPropertyName("timestamp")]
    public required DateTimeOffset Timestamp { get; init; }

    /// <summary>
    /// List of tokens
    /// </summary>
    [JsonPropertyName("tokens")]
    public required IReadOnlyList<Token> Tokens
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Token list version
    /// </summary>
    [JsonPropertyName("version")]
    public required VersionModel Version
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(TokenLists? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Name.ValueEquals(other.Name)
            && LogoUri.ValueEquals(other.LogoUri)
            && Keywords.ValueEquals(other.Keywords)
            && Timestamp.ValueEquals(other.Timestamp)
            && Tokens.ValueEquals(other.Tokens)
            && Version.ValueEquals(other.Version)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Name);
        hash.AddValue(LogoUri);
        hash.AddValue(Keywords);
        hash.AddValue(Timestamp);
        hash.AddValue(Tokens);
        hash.AddValue(Version);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
