using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeleteContainerFleet>))]
public sealed class XAmzTargetDeleteContainerFleet : OpenStringEnum<XAmzTargetDeleteContainerFleet>
{
    private XAmzTargetDeleteContainerFleet(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeleteContainerFleet GameLiftDeleteContainerFleet = new(
        "GameLift.DeleteContainerFleet");

    public TResult Match<TResult>(Func<TResult> onGameLiftDeleteContainerFleet, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == GameLiftDeleteContainerFleet => onGameLiftDeleteContainerFleet(),
            _ => otherwise(Value)
        };

    public void Match(Action onGameLiftDeleteContainerFleet, Action<string> otherwise)
    {
        if (this == GameLiftDeleteContainerFleet) onGameLiftDeleteContainerFleet();
        else otherwise(Value);
    }
}
