using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

/// <summary>
/// Current status of the matchmaking request. QUEUED -- The matchmaking request has been received and is currently waiting to be processed. SEARCHING -- The matchmaking request is currently being processed. REQUIRES_ACCEPTANCE -- A match has been proposed and the players must accept the match. This status is used only with requests that use a matchmaking configuration with a player acceptance requirement. PLACING -- The FlexMatch engine has matched players and is in the process of placing a new game session for the match. COMPLETED -- Players have been matched and a game session is ready to host
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusMatchmakingTicket>))]
public sealed class StatusMatchmakingTicket : OpenStringEnum<StatusMatchmakingTicket>
{
    private StatusMatchmakingTicket(string value) : base(value)
    {
    }

    public static readonly StatusMatchmakingTicket Cancelled = new("CANCELLED");

    public static readonly StatusMatchmakingTicket Completed = new("COMPLETED");

    public static readonly StatusMatchmakingTicket Failed = new("FAILED");

    public static readonly StatusMatchmakingTicket Placing = new("PLACING");

    public static readonly StatusMatchmakingTicket Queued = new("QUEUED");

    public static readonly StatusMatchmakingTicket RequiresAcceptance = new("REQUIRES_ACCEPTANCE");

    public static readonly StatusMatchmakingTicket Searching = new("SEARCHING");

    public static readonly StatusMatchmakingTicket TimedOut = new("TIMED_OUT");

    public TResult Match<TResult>(Func<TResult> onCancelled,
        Func<TResult> onCompleted,
        Func<TResult> onFailed,
        Func<TResult> onPlacing,
        Func<TResult> onQueued,
        Func<TResult> onRequiresAcceptance,
        Func<TResult> onSearching,
        Func<TResult> onTimedOut,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Cancelled => onCancelled(),
            _ when this == Completed => onCompleted(),
            _ when this == Failed => onFailed(),
            _ when this == Placing => onPlacing(),
            _ when this == Queued => onQueued(),
            _ when this == RequiresAcceptance => onRequiresAcceptance(),
            _ when this == Searching => onSearching(),
            _ when this == TimedOut => onTimedOut(),
            _ => otherwise(Value)
        };

    public void Match(Action onCancelled,
        Action onCompleted,
        Action onFailed,
        Action onPlacing,
        Action onQueued,
        Action onRequiresAcceptance,
        Action onSearching,
        Action onTimedOut,
        Action<string> otherwise)
    {
        if (this == Cancelled) onCancelled();
        else if (this == Completed) onCompleted();
        else if (this == Failed) onFailed();
        else if (this == Placing) onPlacing();
        else if (this == Queued) onQueued();
        else if (this == RequiresAcceptance) onRequiresAcceptance();
        else if (this == Searching) onSearching();
        else if (this == TimedOut) onTimedOut();
        else otherwise(Value);
    }
}
