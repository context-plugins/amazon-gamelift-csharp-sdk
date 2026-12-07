using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribePlayerSessions>))]
public sealed class XAmzTargetDescribePlayerSessions : OpenStringEnum<XAmzTargetDescribePlayerSessions>
{
    private XAmzTargetDescribePlayerSessions(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribePlayerSessions GameLiftDescribePlayerSessions = new(
        "GameLift.DescribePlayerSessions");

    public TResult Match<TResult>(Func<TResult> onGameLiftDescribePlayerSessions, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == GameLiftDescribePlayerSessions => onGameLiftDescribePlayerSessions(),
            _ => otherwise(Value)
        };

    public void Match(Action onGameLiftDescribePlayerSessions, Action<string> otherwise)
    {
        if (this == GameLiftDescribePlayerSessions) onGameLiftDescribePlayerSessions();
        else otherwise(Value);
    }
}
