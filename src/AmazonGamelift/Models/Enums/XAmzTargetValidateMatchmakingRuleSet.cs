using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetValidateMatchmakingRuleSet>))]
public sealed class XAmzTargetValidateMatchmakingRuleSet : OpenStringEnum<XAmzTargetValidateMatchmakingRuleSet>
{
    private XAmzTargetValidateMatchmakingRuleSet(string value) : base(value)
    {
    }

    public static readonly XAmzTargetValidateMatchmakingRuleSet GameLiftValidateMatchmakingRuleSet = new(
        "GameLift.ValidateMatchmakingRuleSet");

    public TResult Match<TResult>(Func<TResult> onGameLiftValidateMatchmakingRuleSet,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == GameLiftValidateMatchmakingRuleSet => onGameLiftValidateMatchmakingRuleSet(),
            _ => otherwise(Value)
        };

    public void Match(Action onGameLiftValidateMatchmakingRuleSet, Action<string> otherwise)
    {
        if (this == GameLiftValidateMatchmakingRuleSet) onGameLiftValidateMatchmakingRuleSet();
        else otherwise(Value);
    }
}
