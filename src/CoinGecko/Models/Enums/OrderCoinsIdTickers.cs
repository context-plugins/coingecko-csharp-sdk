using System;
using System.Text.Json.Serialization;
using CoinGecko.Core.Enum;

namespace CoinGecko.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<OrderCoinsIdTickers>))]
public sealed class OrderCoinsIdTickers : OpenStringEnum<OrderCoinsIdTickers>
{
    private OrderCoinsIdTickers(string value) : base(value)
    {
    }

    public static readonly OrderCoinsIdTickers TrustScoreDesc = new("trust_score_desc");

    public static readonly OrderCoinsIdTickers TrustScoreAsc = new("trust_score_asc");

    public static readonly OrderCoinsIdTickers VolumeDesc = new("volume_desc");

    public static readonly OrderCoinsIdTickers VolumeAsc = new("volume_asc");

    public TResult Match<TResult>(Func<TResult> onTrustScoreDesc,
        Func<TResult> onTrustScoreAsc,
        Func<TResult> onVolumeDesc,
        Func<TResult> onVolumeAsc,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == TrustScoreDesc => onTrustScoreDesc(),
            _ when this == TrustScoreAsc => onTrustScoreAsc(),
            _ when this == VolumeDesc => onVolumeDesc(),
            _ when this == VolumeAsc => onVolumeAsc(),
            _ => otherwise(Value)
        };

    public void Match(Action onTrustScoreDesc,
        Action onTrustScoreAsc,
        Action onVolumeDesc,
        Action onVolumeAsc,
        Action<string> otherwise)
    {
        if (this == TrustScoreDesc) onTrustScoreDesc();
        else if (this == TrustScoreAsc) onTrustScoreAsc();
        else if (this == VolumeDesc) onVolumeDesc();
        else if (this == VolumeAsc) onVolumeAsc();
        else otherwise(Value);
    }
}
