using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

/// <summary>
/// Current status of the game session. A game session must have an ACTIVE status to have player sessions.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusGameSession>))]
public sealed class StatusGameSession : OpenStringEnum<StatusGameSession>
{
    private StatusGameSession(string value) : base(value)
    {
    }

    public static readonly StatusGameSession Active = new("ACTIVE");

    public static readonly StatusGameSession Activating = new("ACTIVATING");

    public static readonly StatusGameSession Terminated = new("TERMINATED");

    public static readonly StatusGameSession Terminating = new("TERMINATING");

    public static readonly StatusGameSession Error = new("ERROR");

    public TResult Match<TResult>(Func<TResult> onActive,
        Func<TResult> onActivating,
        Func<TResult> onTerminated,
        Func<TResult> onTerminating,
        Func<TResult> onError,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Active => onActive(),
            _ when this == Activating => onActivating(),
            _ when this == Terminated => onTerminated(),
            _ when this == Terminating => onTerminating(),
            _ when this == Error => onError(),
            _ => otherwise(Value)
        };

    public void Match(Action onActive,
        Action onActivating,
        Action onTerminated,
        Action onTerminating,
        Action onError,
        Action<string> otherwise)
    {
        if (this == Active) onActive();
        else if (this == Activating) onActivating();
        else if (this == Terminated) onTerminated();
        else if (this == Terminating) onTerminating();
        else if (this == Error) onError();
        else otherwise(Value);
    }
}
