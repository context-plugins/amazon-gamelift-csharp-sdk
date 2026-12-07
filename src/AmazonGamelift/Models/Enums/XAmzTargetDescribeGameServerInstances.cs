using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeGameServerInstances>))]
public sealed class XAmzTargetDescribeGameServerInstances : OpenStringEnum<XAmzTargetDescribeGameServerInstances>
{
    private XAmzTargetDescribeGameServerInstances(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeGameServerInstances GameLiftDescribeGameServerInstances = new(
        "GameLift.DescribeGameServerInstances");

    public TResult Match<TResult>(Func<TResult> onGameLiftDescribeGameServerInstances,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == GameLiftDescribeGameServerInstances => onGameLiftDescribeGameServerInstances(),
            _ => otherwise(Value)
        };

    public void Match(Action onGameLiftDescribeGameServerInstances, Action<string> otherwise)
    {
        if (this == GameLiftDescribeGameServerInstances) onGameLiftDescribeGameServerInstances();
        else otherwise(Value);
    }
}
