using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeFleetAttributes>))]
public sealed class XAmzTargetDescribeFleetAttributes : OpenStringEnum<XAmzTargetDescribeFleetAttributes>
{
    private XAmzTargetDescribeFleetAttributes(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeFleetAttributes GameLiftDescribeFleetAttributes = new(
        "GameLift.DescribeFleetAttributes");

    public TResult Match<TResult>(Func<TResult> onGameLiftDescribeFleetAttributes, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == GameLiftDescribeFleetAttributes => onGameLiftDescribeFleetAttributes(),
            _ => otherwise(Value)
        };

    public void Match(Action onGameLiftDescribeFleetAttributes, Action<string> otherwise)
    {
        if (this == GameLiftDescribeFleetAttributes) onGameLiftDescribeFleetAttributes();
        else otherwise(Value);
    }
}
