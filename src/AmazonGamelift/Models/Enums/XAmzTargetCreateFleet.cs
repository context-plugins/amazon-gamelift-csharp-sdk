using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetCreateFleet>))]
public sealed class XAmzTargetCreateFleet : OpenStringEnum<XAmzTargetCreateFleet>
{
    private XAmzTargetCreateFleet(string value) : base(value)
    {
    }

    public static readonly XAmzTargetCreateFleet GameLiftCreateFleet = new("GameLift.CreateFleet");

    public TResult Match<TResult>(Func<TResult> onGameLiftCreateFleet, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == GameLiftCreateFleet => onGameLiftCreateFleet(),
            _ => otherwise(Value)
        };

    public void Match(Action onGameLiftCreateFleet, Action<string> otherwise)
    {
        if (this == GameLiftCreateFleet) onGameLiftCreateFleet();
        else otherwise(Value);
    }
}
