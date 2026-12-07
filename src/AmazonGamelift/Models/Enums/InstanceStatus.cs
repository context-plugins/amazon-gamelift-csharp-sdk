using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<InstanceStatus>))]
public sealed class InstanceStatus : OpenStringEnum<InstanceStatus>
{
    private InstanceStatus(string value) : base(value)
    {
    }

    public static readonly InstanceStatus Active = new("ACTIVE");

    public static readonly InstanceStatus Draining = new("DRAINING");

    public TResult Match<TResult>(Func<TResult> onActive, Func<TResult> onDraining, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Active => onActive(),
            _ when this == Draining => onDraining(),
            _ => otherwise(Value)
        };

    public void Match(Action onActive, Action onDraining, Action<string> otherwise)
    {
        if (this == Active) onActive();
        else if (this == Draining) onDraining();
        else otherwise(Value);
    }
}
