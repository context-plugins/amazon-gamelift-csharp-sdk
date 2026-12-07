using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeInstances>))]
public sealed class XAmzTargetDescribeInstances : OpenStringEnum<XAmzTargetDescribeInstances>
{
    private XAmzTargetDescribeInstances(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeInstances GameLiftDescribeInstances = new("GameLift.DescribeInstances");

    public TResult Match<TResult>(Func<TResult> onGameLiftDescribeInstances, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == GameLiftDescribeInstances => onGameLiftDescribeInstances(),
            _ => otherwise(Value)
        };

    public void Match(Action onGameLiftDescribeInstances, Action<string> otherwise)
    {
        if (this == GameLiftDescribeInstances) onGameLiftDescribeInstances();
        else otherwise(Value);
    }
}
