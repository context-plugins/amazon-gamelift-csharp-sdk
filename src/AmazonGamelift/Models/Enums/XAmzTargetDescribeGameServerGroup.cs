using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeGameServerGroup>))]
public sealed class XAmzTargetDescribeGameServerGroup : OpenStringEnum<XAmzTargetDescribeGameServerGroup>
{
    private XAmzTargetDescribeGameServerGroup(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeGameServerGroup GameLiftDescribeGameServerGroup = new(
        "GameLift.DescribeGameServerGroup");

    public TResult Match<TResult>(Func<TResult> onGameLiftDescribeGameServerGroup, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == GameLiftDescribeGameServerGroup => onGameLiftDescribeGameServerGroup(),
            _ => otherwise(Value)
        };

    public void Match(Action onGameLiftDescribeGameServerGroup, Action<string> otherwise)
    {
        if (this == GameLiftDescribeGameServerGroup) onGameLiftDescribeGameServerGroup();
        else otherwise(Value);
    }
}
