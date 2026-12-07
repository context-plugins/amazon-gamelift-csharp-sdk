using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeFleetEvents>))]
public sealed class XAmzTargetDescribeFleetEvents : OpenStringEnum<XAmzTargetDescribeFleetEvents>
{
    private XAmzTargetDescribeFleetEvents(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeFleetEvents GameLiftDescribeFleetEvents = new(
        "GameLift.DescribeFleetEvents");

    public TResult Match<TResult>(Func<TResult> onGameLiftDescribeFleetEvents, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == GameLiftDescribeFleetEvents => onGameLiftDescribeFleetEvents(),
            _ => otherwise(Value)
        };

    public void Match(Action onGameLiftDescribeFleetEvents, Action<string> otherwise)
    {
        if (this == GameLiftDescribeFleetEvents) onGameLiftDescribeFleetEvents();
        else otherwise(Value);
    }
}
