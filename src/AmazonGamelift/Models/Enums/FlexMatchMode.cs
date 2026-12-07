using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

/// <summary>
/// Indicates whether this matchmaking configuration is being used with Amazon GameLift Servers hosting or as a standalone matchmaking solution. STANDALONE - FlexMatch forms matches and returns match information, including players and team assignments, in a MatchmakingSucceeded event. WITH_QUEUE - FlexMatch forms matches and uses the specified Amazon GameLift Servers queue to start a game session for the match.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<FlexMatchMode>))]
public sealed class FlexMatchMode : OpenStringEnum<FlexMatchMode>
{
    private FlexMatchMode(string value) : base(value)
    {
    }

    public static readonly FlexMatchMode Standalone = new("STANDALONE");

    public static readonly FlexMatchMode WithQueue = new("WITH_QUEUE");

    public TResult Match<TResult>(Func<TResult> onStandalone,
        Func<TResult> onWithQueue,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Standalone => onStandalone(),
            _ when this == WithQueue => onWithQueue(),
            _ => otherwise(Value)
        };

    public void Match(Action onStandalone, Action onWithQueue, Action<string> otherwise)
    {
        if (this == Standalone) onStandalone();
        else if (this == WithQueue) onWithQueue();
        else otherwise(Value);
    }
}
