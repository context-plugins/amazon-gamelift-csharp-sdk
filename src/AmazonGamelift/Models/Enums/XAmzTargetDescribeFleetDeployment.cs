using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeFleetDeployment>))]
public sealed class XAmzTargetDescribeFleetDeployment : OpenStringEnum<XAmzTargetDescribeFleetDeployment>
{
    private XAmzTargetDescribeFleetDeployment(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeFleetDeployment GameLiftDescribeFleetDeployment = new(
        "GameLift.DescribeFleetDeployment");

    public TResult Match<TResult>(Func<TResult> onGameLiftDescribeFleetDeployment, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == GameLiftDescribeFleetDeployment => onGameLiftDescribeFleetDeployment(),
            _ => otherwise(Value)
        };

    public void Match(Action onGameLiftDescribeFleetDeployment, Action<string> otherwise)
    {
        if (this == GameLiftDescribeFleetDeployment) onGameLiftDescribeFleetDeployment();
        else otherwise(Value);
    }
}
