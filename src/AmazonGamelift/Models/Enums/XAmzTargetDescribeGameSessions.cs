using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeGameSessions>))]
public sealed class XAmzTargetDescribeGameSessions : OpenStringEnum<XAmzTargetDescribeGameSessions>
{
    private XAmzTargetDescribeGameSessions(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeGameSessions GameLiftDescribeGameSessions = new(
        "GameLift.DescribeGameSessions");

    public TResult Match<TResult>(Func<TResult> onGameLiftDescribeGameSessions, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == GameLiftDescribeGameSessions => onGameLiftDescribeGameSessions(),
            _ => otherwise(Value)
        };

    public void Match(Action onGameLiftDescribeGameSessions, Action<string> otherwise)
    {
        if (this == GameLiftDescribeGameSessions) onGameLiftDescribeGameSessions();
        else otherwise(Value);
    }
}
