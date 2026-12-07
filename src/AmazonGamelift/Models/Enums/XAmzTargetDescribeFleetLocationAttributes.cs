using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeFleetLocationAttributes>))]
public sealed class XAmzTargetDescribeFleetLocationAttributes : OpenStringEnum<XAmzTargetDescribeFleetLocationAttributes>
{
    private XAmzTargetDescribeFleetLocationAttributes(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeFleetLocationAttributes GameLiftDescribeFleetLocationAttributes = new(
        "GameLift.DescribeFleetLocationAttributes");

    public TResult Match<TResult>(Func<TResult> onGameLiftDescribeFleetLocationAttributes,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == GameLiftDescribeFleetLocationAttributes => onGameLiftDescribeFleetLocationAttributes(),
            _ => otherwise(Value)
        };

    public void Match(Action onGameLiftDescribeFleetLocationAttributes, Action<string> otherwise)
    {
        if (this == GameLiftDescribeFleetLocationAttributes) onGameLiftDescribeFleetLocationAttributes();
        else otherwise(Value);
    }
}
