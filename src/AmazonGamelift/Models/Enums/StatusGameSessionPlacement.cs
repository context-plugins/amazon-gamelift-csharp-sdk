using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

/// <summary>
/// Current status of the game session placement request. PENDING -- The placement request is in the queue waiting to be processed. Game session properties are not yet final. FULFILLED -- A new game session has been successfully placed. Game session properties are now final. CANCELLED -- The placement request was canceled. TIMED_OUT -- A new game session was not successfully created before the time limit expired. You can resubmit the placement request as needed. FAILED -- Amazon GameLift Servers is not able to complete the process of placing the game session. Common reasons are the game session te
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusGameSessionPlacement>))]
public sealed class StatusGameSessionPlacement : OpenStringEnum<StatusGameSessionPlacement>
{
    private StatusGameSessionPlacement(string value) : base(value)
    {
    }

    public static readonly StatusGameSessionPlacement Pending = new("PENDING");

    public static readonly StatusGameSessionPlacement Fulfilled = new("FULFILLED");

    public static readonly StatusGameSessionPlacement Cancelled = new("CANCELLED");

    public static readonly StatusGameSessionPlacement TimedOut = new("TIMED_OUT");

    public static readonly StatusGameSessionPlacement Failed = new("FAILED");

    public TResult Match<TResult>(Func<TResult> onPending,
        Func<TResult> onFulfilled,
        Func<TResult> onCancelled,
        Func<TResult> onTimedOut,
        Func<TResult> onFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Pending => onPending(),
            _ when this == Fulfilled => onFulfilled(),
            _ when this == Cancelled => onCancelled(),
            _ when this == TimedOut => onTimedOut(),
            _ when this == Failed => onFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onPending,
        Action onFulfilled,
        Action onCancelled,
        Action onTimedOut,
        Action onFailed,
        Action<string> otherwise)
    {
        if (this == Pending) onPending();
        else if (this == Fulfilled) onFulfilled();
        else if (this == Cancelled) onCancelled();
        else if (this == TimedOut) onTimedOut();
        else if (this == Failed) onFailed();
        else otherwise(Value);
    }
}
