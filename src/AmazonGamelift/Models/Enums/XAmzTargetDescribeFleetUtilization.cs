using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeFleetUtilization>))]
public sealed class XAmzTargetDescribeFleetUtilization : OpenStringEnum<XAmzTargetDescribeFleetUtilization>
{
    private XAmzTargetDescribeFleetUtilization(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeFleetUtilization GameLiftDescribeFleetUtilization = new(
        "GameLift.DescribeFleetUtilization");

    public TResult Match<TResult>(Func<TResult> onGameLiftDescribeFleetUtilization, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == GameLiftDescribeFleetUtilization => onGameLiftDescribeFleetUtilization(),
            _ => otherwise(Value)
        };

    public void Match(Action onGameLiftDescribeFleetUtilization, Action<string> otherwise)
    {
        if (this == GameLiftDescribeFleetUtilization) onGameLiftDescribeFleetUtilization();
        else otherwise(Value);
    }
}
