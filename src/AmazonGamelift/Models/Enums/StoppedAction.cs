using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<StoppedAction>))]
public sealed class StoppedAction : OpenStringEnum<StoppedAction>
{
    private StoppedAction(string value) : base(value)
    {
    }

    public static readonly StoppedAction AutoScaling = new("AUTO_SCALING");

    public TResult Match<TResult>(Func<TResult> onAutoScaling, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AutoScaling => onAutoScaling(),
            _ => otherwise(Value)
        };

    public void Match(Action onAutoScaling, Action<string> otherwise)
    {
        if (this == AutoScaling) onAutoScaling();
        else otherwise(Value);
    }
}
