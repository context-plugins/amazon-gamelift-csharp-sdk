using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Filter>))]
public sealed class Filter : OpenStringEnum<Filter>
{
    private Filter(string value) : base(value)
    {
    }

    public static readonly Filter Aws = new("AWS");

    public static readonly Filter Custom = new("CUSTOM");

    public TResult Match<TResult>(Func<TResult> onAws, Func<TResult> onCustom, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Aws => onAws(),
            _ when this == Custom => onCustom(),
            _ => otherwise(Value)
        };

    public void Match(Action onAws, Action onCustom, Action<string> otherwise)
    {
        if (this == Aws) onAws();
        else if (this == Custom) onCustom();
        else otherwise(Value);
    }
}
