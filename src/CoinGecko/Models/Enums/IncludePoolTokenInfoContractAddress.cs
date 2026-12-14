using System;
using System.Text.Json.Serialization;
using CoinGecko.Core.Enum;

namespace CoinGecko.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<IncludePoolTokenInfoContractAddress>))]
public sealed class IncludePoolTokenInfoContractAddress : OpenStringEnum<IncludePoolTokenInfoContractAddress>
{
    private IncludePoolTokenInfoContractAddress(string value) : base(value)
    {
    }

    public static readonly IncludePoolTokenInfoContractAddress Pool = new("pool");

    public TResult Match<TResult>(Func<TResult> onPool, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Pool => onPool(),
            _ => otherwise(Value)
        };

    public void Match(Action onPool, Action<string> otherwise)
    {
        if (this == Pool) onPool();
        else otherwise(Value);
    }
}
