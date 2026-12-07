using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeMatchmakingConfigurations>))]
public sealed class XAmzTargetDescribeMatchmakingConfigurations : OpenStringEnum<XAmzTargetDescribeMatchmakingConfigurations>
{
    private XAmzTargetDescribeMatchmakingConfigurations(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeMatchmakingConfigurations GameLiftDescribeMatchmakingConfigurations = new(
        "GameLift.DescribeMatchmakingConfigurations");

    public TResult Match<TResult>(Func<TResult> onGameLiftDescribeMatchmakingConfigurations,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == GameLiftDescribeMatchmakingConfigurations => onGameLiftDescribeMatchmakingConfigurations(),
            _ => otherwise(Value)
        };

    public void Match(Action onGameLiftDescribeMatchmakingConfigurations, Action<string> otherwise)
    {
        if (this == GameLiftDescribeMatchmakingConfigurations) onGameLiftDescribeMatchmakingConfigurations();
        else otherwise(Value);
    }
}
