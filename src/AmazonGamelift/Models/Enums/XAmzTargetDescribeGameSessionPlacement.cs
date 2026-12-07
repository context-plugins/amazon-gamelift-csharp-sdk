using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeGameSessionPlacement>))]
public sealed class XAmzTargetDescribeGameSessionPlacement : OpenStringEnum<XAmzTargetDescribeGameSessionPlacement>
{
    private XAmzTargetDescribeGameSessionPlacement(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeGameSessionPlacement GameLiftDescribeGameSessionPlacement = new(
        "GameLift.DescribeGameSessionPlacement");

    public TResult Match<TResult>(Func<TResult> onGameLiftDescribeGameSessionPlacement,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == GameLiftDescribeGameSessionPlacement => onGameLiftDescribeGameSessionPlacement(),
            _ => otherwise(Value)
        };

    public void Match(Action onGameLiftDescribeGameSessionPlacement, Action<string> otherwise)
    {
        if (this == GameLiftDescribeGameSessionPlacement) onGameLiftDescribeGameSessionPlacement();
        else otherwise(Value);
    }
}
