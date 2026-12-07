using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUpdateContainerFleet>))]
public sealed class XAmzTargetUpdateContainerFleet : OpenStringEnum<XAmzTargetUpdateContainerFleet>
{
    private XAmzTargetUpdateContainerFleet(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUpdateContainerFleet GameLiftUpdateContainerFleet = new(
        "GameLift.UpdateContainerFleet");

    public TResult Match<TResult>(Func<TResult> onGameLiftUpdateContainerFleet, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == GameLiftUpdateContainerFleet => onGameLiftUpdateContainerFleet(),
            _ => otherwise(Value)
        };

    public void Match(Action onGameLiftUpdateContainerFleet, Action<string> otherwise)
    {
        if (this == GameLiftUpdateContainerFleet) onGameLiftUpdateContainerFleet();
        else otherwise(Value);
    }
}
