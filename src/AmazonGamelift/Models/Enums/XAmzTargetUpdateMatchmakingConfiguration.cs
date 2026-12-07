using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUpdateMatchmakingConfiguration>))]
public sealed class XAmzTargetUpdateMatchmakingConfiguration : OpenStringEnum<XAmzTargetUpdateMatchmakingConfiguration>
{
    private XAmzTargetUpdateMatchmakingConfiguration(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUpdateMatchmakingConfiguration GameLiftUpdateMatchmakingConfiguration = new(
        "GameLift.UpdateMatchmakingConfiguration");

    public TResult Match<TResult>(Func<TResult> onGameLiftUpdateMatchmakingConfiguration,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == GameLiftUpdateMatchmakingConfiguration => onGameLiftUpdateMatchmakingConfiguration(),
            _ => otherwise(Value)
        };

    public void Match(Action onGameLiftUpdateMatchmakingConfiguration, Action<string> otherwise)
    {
        if (this == GameLiftUpdateMatchmakingConfiguration) onGameLiftUpdateMatchmakingConfiguration();
        else otherwise(Value);
    }
}
