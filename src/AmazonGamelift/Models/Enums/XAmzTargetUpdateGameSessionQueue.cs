using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUpdateGameSessionQueue>))]
public sealed class XAmzTargetUpdateGameSessionQueue : OpenStringEnum<XAmzTargetUpdateGameSessionQueue>
{
    private XAmzTargetUpdateGameSessionQueue(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUpdateGameSessionQueue GameLiftUpdateGameSessionQueue = new(
        "GameLift.UpdateGameSessionQueue");

    public TResult Match<TResult>(Func<TResult> onGameLiftUpdateGameSessionQueue, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == GameLiftUpdateGameSessionQueue => onGameLiftUpdateGameSessionQueue(),
            _ => otherwise(Value)
        };

    public void Match(Action onGameLiftUpdateGameSessionQueue, Action<string> otherwise)
    {
        if (this == GameLiftUpdateGameSessionQueue) onGameLiftUpdateGameSessionQueue();
        else otherwise(Value);
    }
}
