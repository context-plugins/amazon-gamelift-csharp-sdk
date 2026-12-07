using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeleteGameSessionQueue>))]
public sealed class XAmzTargetDeleteGameSessionQueue : OpenStringEnum<XAmzTargetDeleteGameSessionQueue>
{
    private XAmzTargetDeleteGameSessionQueue(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeleteGameSessionQueue GameLiftDeleteGameSessionQueue = new(
        "GameLift.DeleteGameSessionQueue");

    public TResult Match<TResult>(Func<TResult> onGameLiftDeleteGameSessionQueue, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == GameLiftDeleteGameSessionQueue => onGameLiftDeleteGameSessionQueue(),
            _ => otherwise(Value)
        };

    public void Match(Action onGameLiftDeleteGameSessionQueue, Action<string> otherwise)
    {
        if (this == GameLiftDeleteGameSessionQueue) onGameLiftDeleteGameSessionQueue();
        else otherwise(Value);
    }
}
