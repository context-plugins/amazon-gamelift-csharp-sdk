using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeleteFleet>))]
public sealed class XAmzTargetDeleteFleet : OpenStringEnum<XAmzTargetDeleteFleet>
{
    private XAmzTargetDeleteFleet(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeleteFleet GameLiftDeleteFleet = new("GameLift.DeleteFleet");

    public TResult Match<TResult>(Func<TResult> onGameLiftDeleteFleet, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == GameLiftDeleteFleet => onGameLiftDeleteFleet(),
            _ => otherwise(Value)
        };

    public void Match(Action onGameLiftDeleteFleet, Action<string> otherwise)
    {
        if (this == GameLiftDeleteFleet) onGameLiftDeleteFleet();
        else otherwise(Value);
    }
}
