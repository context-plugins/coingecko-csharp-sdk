using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using CoinGecko.Core.Extensions;
using CoinGecko.Core.Models;

namespace CoinGecko.Models.AnyOf;

[JsonConverter(typeof(PublicTreasuryConverter))]
public record PublicTreasury
{
    private readonly Optional<CompanyTreasury> _companyTreasuryValue;

    private readonly Optional<GovernmentTreasury> _governmentTreasuryValue;

    private readonly Optional<UnknownArm> _unknownValue;

    private PublicTreasury(Optional<CompanyTreasury> companyTreasuryValue,
        Optional<GovernmentTreasury> governmentTreasuryValue,
        Optional<UnknownArm> unknownValue)
    {
        _companyTreasuryValue = companyTreasuryValue;
        _governmentTreasuryValue = governmentTreasuryValue;
        _unknownValue = unknownValue;
    }

    public static PublicTreasury CompanyTreasury(CompanyTreasury value) =>
        new(Optional<CompanyTreasury>.Some(value), default, default);

    public static PublicTreasury GovernmentTreasury(GovernmentTreasury value) =>
        new(default, Optional<GovernmentTreasury>.Some(value), default);

    internal static PublicTreasury Unknown(JsonElement value) =>
        new(default, default, Optional<UnknownArm>.Some(new UnknownArm(value)));

    public bool TryGetCompanyTreasury([NotNullWhen(true)] out CompanyTreasury? value) =>
        _companyTreasuryValue.TryGetValue(out value);

    public bool TryGetGovernmentTreasury([NotNullWhen(true)] out GovernmentTreasury? value) =>
        _governmentTreasuryValue.TryGetValue(out value);

    public bool TryGetUnknown(out JsonElement value) => _unknownValue.TryGetValue(out value);

    public static implicit operator PublicTreasury(CompanyTreasury value) => CompanyTreasury(value);

    public static implicit operator PublicTreasury(GovernmentTreasury value) => GovernmentTreasury(value);

    public TResult Match<TResult>(Func<CompanyTreasury, TResult> onCompanyTreasury,
        Func<GovernmentTreasury, TResult> onGovernmentTreasury,
        Func<JsonElement, TResult> otherwise) =>
        this switch
        {
            _ when TryGetCompanyTreasury(out var companyTreasuryValue) => onCompanyTreasury(companyTreasuryValue),
            _ when TryGetGovernmentTreasury(out var governmentTreasuryValue) => onGovernmentTreasury(
                governmentTreasuryValue),
            _ when TryGetUnknown(out var unknownValue) => otherwise(unknownValue),
            _ => throw new InvalidOperationException($"{nameof(PublicTreasury)} holds no value.")
        };

    public void Match(Action<CompanyTreasury> onCompanyTreasury,
        Action<GovernmentTreasury> onGovernmentTreasury,
        Action<JsonElement> otherwise)
    {
        if (TryGetCompanyTreasury(out var companyTreasuryValue)) onCompanyTreasury(companyTreasuryValue);
        else if (TryGetGovernmentTreasury(out var governmentTreasuryValue)) onGovernmentTreasury(
            governmentTreasuryValue);
        else if (TryGetUnknown(out var unknownValue)) otherwise(unknownValue);
        else throw new InvalidOperationException($"{nameof(PublicTreasury)} holds no value.");
    }

    public virtual bool Equals(PublicTreasury? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return this switch
        {
            _ when TryGetCompanyTreasury(out var value) => other.TryGetCompanyTreasury(out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetGovernmentTreasury(out var value) => other.TryGetGovernmentTreasury(out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetUnknown(out var value) => other.TryGetUnknown(out var otherValue)
                && value.ValueEquals(otherValue),
            _ => false
        };
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);

        if (TryGetCompanyTreasury(out var companyTreasuryValue))
        {
            hash.Add(0);
            hash.AddValue(companyTreasuryValue);
        }
        else if (TryGetGovernmentTreasury(out var governmentTreasuryValue))
        {
            hash.Add(1);
            hash.AddValue(governmentTreasuryValue);
        }
        else if (TryGetUnknown(out var unknownValue))
        {
            hash.Add(2);
            hash.AddValue(unknownValue);
        }

        return hash.ToHashCode();
    }
}

file sealed class PublicTreasuryConverter : JsonConverter<PublicTreasury>
{
    public override PublicTreasury Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        if (JsonSerializer.TryDeserialize<CompanyTreasury>(root, options, out var companyTreasuryValue))
        {
            return PublicTreasury.CompanyTreasury(companyTreasuryValue);
        }
        if (JsonSerializer.TryDeserialize<GovernmentTreasury>(root, options, out var governmentTreasuryValue))
        {
            return PublicTreasury.GovernmentTreasury(governmentTreasuryValue);
        }
        return PublicTreasury.Unknown(root);
    }

    public override void Write(Utf8JsonWriter writer, PublicTreasury value, JsonSerializerOptions options)
    {
        if (value.TryGetCompanyTreasury(out var companyTreasuryValue))
        {
            JsonSerializer.Serialize(writer, companyTreasuryValue, options);
        }
        else if (value.TryGetGovernmentTreasury(out var governmentTreasuryValue))
        {
            JsonSerializer.Serialize(writer, governmentTreasuryValue, options);
        }
        else if (value.TryGetUnknown(out var unknownValue))
        {
            unknownValue.WriteTo(writer);
        }
        else
        {
            throw new JsonException($"{nameof(PublicTreasury)} contains no valid value to serialize.");
        }
    }
}
