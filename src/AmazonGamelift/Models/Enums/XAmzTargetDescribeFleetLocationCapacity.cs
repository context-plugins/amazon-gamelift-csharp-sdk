using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeFleetLocationCapacity>))]
public sealed class XAmzTargetDescribeFleetLocationCapacity : OpenStringEnum<XAmzTargetDescribeFleetLocationCapacity>
{
    private XAmzTargetDescribeFleetLocationCapacity(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeFleetLocationCapacity GameLiftDescribeFleetLocationCapacity = new(
        "GameLift.DescribeFleetLocationCapacity");

    public TResult Match<TResult>(Func<TResult> onGameLiftDescribeFleetLocationCapacity,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == GameLiftDescribeFleetLocationCapacity => onGameLiftDescribeFleetLocationCapacity(),
            _ => otherwise(Value)
        };

    public void Match(Action onGameLiftDescribeFleetLocationCapacity, Action<string> otherwise)
    {
        if (this == GameLiftDescribeFleetLocationCapacity) onGameLiftDescribeFleetLocationCapacity();
        else otherwise(Value);
    }
}
