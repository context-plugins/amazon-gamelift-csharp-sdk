using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeFleetCapacity>))]
public sealed class XAmzTargetDescribeFleetCapacity : OpenStringEnum<XAmzTargetDescribeFleetCapacity>
{
    private XAmzTargetDescribeFleetCapacity(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeFleetCapacity GameLiftDescribeFleetCapacity = new(
        "GameLift.DescribeFleetCapacity");

    public TResult Match<TResult>(Func<TResult> onGameLiftDescribeFleetCapacity, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == GameLiftDescribeFleetCapacity => onGameLiftDescribeFleetCapacity(),
            _ => otherwise(Value)
        };

    public void Match(Action onGameLiftDescribeFleetCapacity, Action<string> otherwise)
    {
        if (this == GameLiftDescribeFleetCapacity) onGameLiftDescribeFleetCapacity();
        else otherwise(Value);
    }
}
