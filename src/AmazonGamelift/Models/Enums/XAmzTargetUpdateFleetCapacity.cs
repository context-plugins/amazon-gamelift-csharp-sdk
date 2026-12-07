using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUpdateFleetCapacity>))]
public sealed class XAmzTargetUpdateFleetCapacity : OpenStringEnum<XAmzTargetUpdateFleetCapacity>
{
    private XAmzTargetUpdateFleetCapacity(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUpdateFleetCapacity GameLiftUpdateFleetCapacity = new(
        "GameLift.UpdateFleetCapacity");

    public TResult Match<TResult>(Func<TResult> onGameLiftUpdateFleetCapacity, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == GameLiftUpdateFleetCapacity => onGameLiftUpdateFleetCapacity(),
            _ => otherwise(Value)
        };

    public void Match(Action onGameLiftUpdateFleetCapacity, Action<string> otherwise)
    {
        if (this == GameLiftUpdateFleetCapacity) onGameLiftUpdateFleetCapacity();
        else otherwise(Value);
    }
}
