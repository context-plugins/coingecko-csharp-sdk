using System;
using System.Text.Json.Serialization;
using CoinGecko.Core.Enum;

namespace CoinGecko.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<IncludeTokensInfoRecentUpdated>))]
public sealed class IncludeTokensInfoRecentUpdated : OpenStringEnum<IncludeTokensInfoRecentUpdated>
{
    private IncludeTokensInfoRecentUpdated(string value) : base(value)
    {
    }

    public static readonly IncludeTokensInfoRecentUpdated Network = new("network");

    public TResult Match<TResult>(Func<TResult> onNetwork, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Network => onNetwork(),
            _ => otherwise(Value)
        };

    public void Match(Action onNetwork, Action<string> otherwise)
    {
        if (this == Network) onNetwork();
        else otherwise(Value);
    }
}
