using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Extensions;
using AmazonGamelift.Core.Models;

namespace AmazonGamelift.Models;

public record AttributeValue
{
    /// <summary>
    /// For single string values. Maximum string length is 100 characters.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("S")]
    public string? S { get; init; }

    /// <summary>
    /// For number values, expressed as double.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("N")]
    public double? N { get; init; }

    /// <summary>
    /// For a list of up to 100 strings. Maximum length for each string is 100 characters. Duplicate values are not recognized; all occurrences of the repeated value after the first of a repeated value are ignored.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SL")]
    public IReadOnlyList<string>? Sl { get; init; }

    /// <summary>
    /// For a map of up to 10 data type:value pairs. Maximum length for each string value is 100 characters.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SDM")]
    public IReadOnlyDictionary<string, double>? Sdm
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AttributeValue? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return S.ValueEquals(other.S)
            && N.ValueEquals(other.N)
            && Sl.ValueEquals(other.Sl)
            && Sdm.ValueEquals(other.Sdm)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(S);
        hash.AddValue(N);
        hash.AddValue(Sl);
        hash.AddValue(Sdm);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
