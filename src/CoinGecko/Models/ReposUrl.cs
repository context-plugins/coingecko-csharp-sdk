using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using CoinGecko.Core.Extensions;
using CoinGecko.Core.Models;

namespace CoinGecko.Models;

/// <summary>
/// Repository URL
/// </summary>
public record ReposUrl
{
    /// <summary>
    /// GitHub repository URL
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("github")]
    public IReadOnlyList<string>? Github { get; init; }

    /// <summary>
    /// Bitbucket repository URL
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("bitbucket")]
    public IReadOnlyList<string>? Bitbucket { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ReposUrl? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Github.ValueEquals(other.Github)
            && Bitbucket.ValueEquals(other.Bitbucket)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Github);
        hash.AddValue(Bitbucket);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
