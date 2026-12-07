using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<SuspendedAction>))]
public sealed class SuspendedAction : OpenStringEnum<SuspendedAction>
{
    private SuspendedAction(string value) : base(value)
    {
    }

    public static readonly SuspendedAction ReplaceInstanceTypes = new("REPLACE_INSTANCE_TYPES");

    public TResult Match<TResult>(Func<TResult> onReplaceInstanceTypes, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ReplaceInstanceTypes => onReplaceInstanceTypes(),
            _ => otherwise(Value)
        };

    public void Match(Action onReplaceInstanceTypes, Action<string> otherwise)
    {
        if (this == ReplaceInstanceTypes) onReplaceInstanceTypes();
        else otherwise(Value);
    }
}
