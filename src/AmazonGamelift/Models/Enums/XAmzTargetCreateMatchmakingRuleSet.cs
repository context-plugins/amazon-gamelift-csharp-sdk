using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetCreateMatchmakingRuleSet>))]
public sealed class XAmzTargetCreateMatchmakingRuleSet : OpenStringEnum<XAmzTargetCreateMatchmakingRuleSet>
{
    private XAmzTargetCreateMatchmakingRuleSet(string value) : base(value)
    {
    }

    public static readonly XAmzTargetCreateMatchmakingRuleSet GameLiftCreateMatchmakingRuleSet = new(
        "GameLift.CreateMatchmakingRuleSet");

    public TResult Match<TResult>(Func<TResult> onGameLiftCreateMatchmakingRuleSet, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == GameLiftCreateMatchmakingRuleSet => onGameLiftCreateMatchmakingRuleSet(),
            _ => otherwise(Value)
        };

    public void Match(Action onGameLiftCreateMatchmakingRuleSet, Action<string> otherwise)
    {
        if (this == GameLiftCreateMatchmakingRuleSet) onGameLiftCreateMatchmakingRuleSet();
        else otherwise(Value);
    }
}
