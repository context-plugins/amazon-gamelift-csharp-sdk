using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetCreateMatchmakingConfiguration>))]
public sealed class XAmzTargetCreateMatchmakingConfiguration : OpenStringEnum<XAmzTargetCreateMatchmakingConfiguration>
{
    private XAmzTargetCreateMatchmakingConfiguration(string value) : base(value)
    {
    }

    public static readonly XAmzTargetCreateMatchmakingConfiguration GameLiftCreateMatchmakingConfiguration = new(
        "GameLift.CreateMatchmakingConfiguration");

    public TResult Match<TResult>(Func<TResult> onGameLiftCreateMatchmakingConfiguration,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == GameLiftCreateMatchmakingConfiguration => onGameLiftCreateMatchmakingConfiguration(),
            _ => otherwise(Value)
        };

    public void Match(Action onGameLiftCreateMatchmakingConfiguration, Action<string> otherwise)
    {
        if (this == GameLiftCreateMatchmakingConfiguration) onGameLiftCreateMatchmakingConfiguration();
        else otherwise(Value);
    }
}
