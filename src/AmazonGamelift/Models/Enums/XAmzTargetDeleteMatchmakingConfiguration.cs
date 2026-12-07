using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeleteMatchmakingConfiguration>))]
public sealed class XAmzTargetDeleteMatchmakingConfiguration : OpenStringEnum<XAmzTargetDeleteMatchmakingConfiguration>
{
    private XAmzTargetDeleteMatchmakingConfiguration(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeleteMatchmakingConfiguration GameLiftDeleteMatchmakingConfiguration = new(
        "GameLift.DeleteMatchmakingConfiguration");

    public TResult Match<TResult>(Func<TResult> onGameLiftDeleteMatchmakingConfiguration,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == GameLiftDeleteMatchmakingConfiguration => onGameLiftDeleteMatchmakingConfiguration(),
            _ => otherwise(Value)
        };

    public void Match(Action onGameLiftDeleteMatchmakingConfiguration, Action<string> otherwise)
    {
        if (this == GameLiftDeleteMatchmakingConfiguration) onGameLiftDeleteMatchmakingConfiguration();
        else otherwise(Value);
    }
}
