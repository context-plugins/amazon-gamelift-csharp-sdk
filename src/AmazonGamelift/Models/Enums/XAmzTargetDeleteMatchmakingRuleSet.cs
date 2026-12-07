using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeleteMatchmakingRuleSet>))]
public sealed class XAmzTargetDeleteMatchmakingRuleSet : OpenStringEnum<XAmzTargetDeleteMatchmakingRuleSet>
{
    private XAmzTargetDeleteMatchmakingRuleSet(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeleteMatchmakingRuleSet GameLiftDeleteMatchmakingRuleSet = new(
        "GameLift.DeleteMatchmakingRuleSet");

    public TResult Match<TResult>(Func<TResult> onGameLiftDeleteMatchmakingRuleSet, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == GameLiftDeleteMatchmakingRuleSet => onGameLiftDeleteMatchmakingRuleSet(),
            _ => otherwise(Value)
        };

    public void Match(Action onGameLiftDeleteMatchmakingRuleSet, Action<string> otherwise)
    {
        if (this == GameLiftDeleteMatchmakingRuleSet) onGameLiftDeleteMatchmakingRuleSet();
        else otherwise(Value);
    }
}
