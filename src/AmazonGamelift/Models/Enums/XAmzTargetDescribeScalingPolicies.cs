using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeScalingPolicies>))]
public sealed class XAmzTargetDescribeScalingPolicies : OpenStringEnum<XAmzTargetDescribeScalingPolicies>
{
    private XAmzTargetDescribeScalingPolicies(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeScalingPolicies GameLiftDescribeScalingPolicies = new(
        "GameLift.DescribeScalingPolicies");

    public TResult Match<TResult>(Func<TResult> onGameLiftDescribeScalingPolicies, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == GameLiftDescribeScalingPolicies => onGameLiftDescribeScalingPolicies(),
            _ => otherwise(Value)
        };

    public void Match(Action onGameLiftDescribeScalingPolicies, Action<string> otherwise)
    {
        if (this == GameLiftDescribeScalingPolicies) onGameLiftDescribeScalingPolicies();
        else otherwise(Value);
    }
}
