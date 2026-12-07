using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeMatchmaking>))]
public sealed class XAmzTargetDescribeMatchmaking : OpenStringEnum<XAmzTargetDescribeMatchmaking>
{
    private XAmzTargetDescribeMatchmaking(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeMatchmaking GameLiftDescribeMatchmaking = new(
        "GameLift.DescribeMatchmaking");

    public TResult Match<TResult>(Func<TResult> onGameLiftDescribeMatchmaking, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == GameLiftDescribeMatchmaking => onGameLiftDescribeMatchmaking(),
            _ => otherwise(Value)
        };

    public void Match(Action onGameLiftDescribeMatchmaking, Action<string> otherwise)
    {
        if (this == GameLiftDescribeMatchmaking) onGameLiftDescribeMatchmaking();
        else otherwise(Value);
    }
}
