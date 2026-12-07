using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeEc2InstanceLimits>))]
public sealed class XAmzTargetDescribeEc2InstanceLimits : OpenStringEnum<XAmzTargetDescribeEc2InstanceLimits>
{
    private XAmzTargetDescribeEc2InstanceLimits(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeEc2InstanceLimits GameLiftDescribeEc2InstanceLimits = new(
        "GameLift.DescribeEC2InstanceLimits");

    public TResult Match<TResult>(Func<TResult> onGameLiftDescribeEc2InstanceLimits, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == GameLiftDescribeEc2InstanceLimits => onGameLiftDescribeEc2InstanceLimits(),
            _ => otherwise(Value)
        };

    public void Match(Action onGameLiftDescribeEc2InstanceLimits, Action<string> otherwise)
    {
        if (this == GameLiftDescribeEc2InstanceLimits) onGameLiftDescribeEc2InstanceLimits();
        else otherwise(Value);
    }
}
