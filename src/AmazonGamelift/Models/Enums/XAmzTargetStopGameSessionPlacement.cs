using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetStopGameSessionPlacement>))]
public sealed class XAmzTargetStopGameSessionPlacement : OpenStringEnum<XAmzTargetStopGameSessionPlacement>
{
    private XAmzTargetStopGameSessionPlacement(string value) : base(value)
    {
    }

    public static readonly XAmzTargetStopGameSessionPlacement GameLiftStopGameSessionPlacement = new(
        "GameLift.StopGameSessionPlacement");

    public TResult Match<TResult>(Func<TResult> onGameLiftStopGameSessionPlacement, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == GameLiftStopGameSessionPlacement => onGameLiftStopGameSessionPlacement(),
            _ => otherwise(Value)
        };

    public void Match(Action onGameLiftStopGameSessionPlacement, Action<string> otherwise)
    {
        if (this == GameLiftStopGameSessionPlacement) onGameLiftStopGameSessionPlacement();
        else otherwise(Value);
    }
}
