using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetStopMatchmaking>))]
public sealed class XAmzTargetStopMatchmaking : OpenStringEnum<XAmzTargetStopMatchmaking>
{
    private XAmzTargetStopMatchmaking(string value) : base(value)
    {
    }

    public static readonly XAmzTargetStopMatchmaking GameLiftStopMatchmaking = new("GameLift.StopMatchmaking");

    public TResult Match<TResult>(Func<TResult> onGameLiftStopMatchmaking, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == GameLiftStopMatchmaking => onGameLiftStopMatchmaking(),
            _ => otherwise(Value)
        };

    public void Match(Action onGameLiftStopMatchmaking, Action<string> otherwise)
    {
        if (this == GameLiftStopMatchmaking) onGameLiftStopMatchmaking();
        else otherwise(Value);
    }
}
