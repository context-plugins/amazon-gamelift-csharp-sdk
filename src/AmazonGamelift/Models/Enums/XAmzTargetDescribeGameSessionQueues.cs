using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeGameSessionQueues>))]
public sealed class XAmzTargetDescribeGameSessionQueues : OpenStringEnum<XAmzTargetDescribeGameSessionQueues>
{
    private XAmzTargetDescribeGameSessionQueues(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeGameSessionQueues GameLiftDescribeGameSessionQueues = new(
        "GameLift.DescribeGameSessionQueues");

    public TResult Match<TResult>(Func<TResult> onGameLiftDescribeGameSessionQueues, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == GameLiftDescribeGameSessionQueues => onGameLiftDescribeGameSessionQueues(),
            _ => otherwise(Value)
        };

    public void Match(Action onGameLiftDescribeGameSessionQueues, Action<string> otherwise)
    {
        if (this == GameLiftDescribeGameSessionQueues) onGameLiftDescribeGameSessionQueues();
        else otherwise(Value);
    }
}
