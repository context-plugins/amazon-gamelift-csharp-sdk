using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeMatchmakingRuleSets>))]
public sealed class XAmzTargetDescribeMatchmakingRuleSets : OpenStringEnum<XAmzTargetDescribeMatchmakingRuleSets>
{
    private XAmzTargetDescribeMatchmakingRuleSets(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeMatchmakingRuleSets GameLiftDescribeMatchmakingRuleSets = new(
        "GameLift.DescribeMatchmakingRuleSets");

    public TResult Match<TResult>(Func<TResult> onGameLiftDescribeMatchmakingRuleSets,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == GameLiftDescribeMatchmakingRuleSets => onGameLiftDescribeMatchmakingRuleSets(),
            _ => otherwise(Value)
        };

    public void Match(Action onGameLiftDescribeMatchmakingRuleSets, Action<string> otherwise)
    {
        if (this == GameLiftDescribeMatchmakingRuleSets) onGameLiftDescribeMatchmakingRuleSets();
        else otherwise(Value);
    }
}
