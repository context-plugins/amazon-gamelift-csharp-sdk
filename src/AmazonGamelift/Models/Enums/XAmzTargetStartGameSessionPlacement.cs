using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetStartGameSessionPlacement>))]
public sealed class XAmzTargetStartGameSessionPlacement : OpenStringEnum<XAmzTargetStartGameSessionPlacement>
{
    private XAmzTargetStartGameSessionPlacement(string value) : base(value)
    {
    }

    public static readonly XAmzTargetStartGameSessionPlacement GameLiftStartGameSessionPlacement = new(
        "GameLift.StartGameSessionPlacement");

    public TResult Match<TResult>(Func<TResult> onGameLiftStartGameSessionPlacement, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == GameLiftStartGameSessionPlacement => onGameLiftStartGameSessionPlacement(),
            _ => otherwise(Value)
        };

    public void Match(Action onGameLiftStartGameSessionPlacement, Action<string> otherwise)
    {
        if (this == GameLiftStartGameSessionPlacement) onGameLiftStartGameSessionPlacement();
        else otherwise(Value);
    }
}
