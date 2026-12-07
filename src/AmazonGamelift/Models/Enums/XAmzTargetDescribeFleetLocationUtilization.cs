using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeFleetLocationUtilization>))]
public sealed class XAmzTargetDescribeFleetLocationUtilization : OpenStringEnum<XAmzTargetDescribeFleetLocationUtilization>
{
    private XAmzTargetDescribeFleetLocationUtilization(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeFleetLocationUtilization GameLiftDescribeFleetLocationUtilization = new(
        "GameLift.DescribeFleetLocationUtilization");

    public TResult Match<TResult>(Func<TResult> onGameLiftDescribeFleetLocationUtilization,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == GameLiftDescribeFleetLocationUtilization => onGameLiftDescribeFleetLocationUtilization(),
            _ => otherwise(Value)
        };

    public void Match(Action onGameLiftDescribeFleetLocationUtilization, Action<string> otherwise)
    {
        if (this == GameLiftDescribeFleetLocationUtilization) onGameLiftDescribeFleetLocationUtilization();
        else otherwise(Value);
    }
}
