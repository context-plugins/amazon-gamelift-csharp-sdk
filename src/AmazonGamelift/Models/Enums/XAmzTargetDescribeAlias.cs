using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeAlias>))]
public sealed class XAmzTargetDescribeAlias : OpenStringEnum<XAmzTargetDescribeAlias>
{
    private XAmzTargetDescribeAlias(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeAlias GameLiftDescribeAlias = new("GameLift.DescribeAlias");

    public TResult Match<TResult>(Func<TResult> onGameLiftDescribeAlias, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == GameLiftDescribeAlias => onGameLiftDescribeAlias(),
            _ => otherwise(Value)
        };

    public void Match(Action onGameLiftDescribeAlias, Action<string> otherwise)
    {
        if (this == GameLiftDescribeAlias) onGameLiftDescribeAlias();
        else otherwise(Value);
    }
}
