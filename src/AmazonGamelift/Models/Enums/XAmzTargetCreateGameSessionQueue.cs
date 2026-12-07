using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetCreateGameSessionQueue>))]
public sealed class XAmzTargetCreateGameSessionQueue : OpenStringEnum<XAmzTargetCreateGameSessionQueue>
{
    private XAmzTargetCreateGameSessionQueue(string value) : base(value)
    {
    }

    public static readonly XAmzTargetCreateGameSessionQueue GameLiftCreateGameSessionQueue = new(
        "GameLift.CreateGameSessionQueue");

    public TResult Match<TResult>(Func<TResult> onGameLiftCreateGameSessionQueue, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == GameLiftCreateGameSessionQueue => onGameLiftCreateGameSessionQueue(),
            _ => otherwise(Value)
        };

    public void Match(Action onGameLiftCreateGameSessionQueue, Action<string> otherwise)
    {
        if (this == GameLiftCreateGameSessionQueue) onGameLiftCreateGameSessionQueue();
        else otherwise(Value);
    }
}
