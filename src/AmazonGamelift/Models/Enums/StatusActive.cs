using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<StatusActive>))]
public sealed class StatusActive : OpenStringEnum<StatusActive>
{
    private StatusActive(string value) : base(value)
    {
    }

    public static readonly StatusActive Activating = new("ACTIVATING");

    public static readonly StatusActive Active = new("ACTIVE");

    public static readonly StatusActive Connected = new("CONNECTED");

    public static readonly StatusActive PendingClientReconnection = new("PENDING_CLIENT_RECONNECTION");

    public static readonly StatusActive Reconnecting = new("RECONNECTING");

    public static readonly StatusActive Terminating = new("TERMINATING");

    public static readonly StatusActive Terminated = new("TERMINATED");

    public static readonly StatusActive Error = new("ERROR");

    public TResult Match<TResult>(Func<TResult> onActivating,
        Func<TResult> onActive,
        Func<TResult> onConnected,
        Func<TResult> onPendingClientReconnection,
        Func<TResult> onReconnecting,
        Func<TResult> onTerminating,
        Func<TResult> onTerminated,
        Func<TResult> onError,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Activating => onActivating(),
            _ when this == Active => onActive(),
            _ when this == Connected => onConnected(),
            _ when this == PendingClientReconnection => onPendingClientReconnection(),
            _ when this == Reconnecting => onReconnecting(),
            _ when this == Terminating => onTerminating(),
            _ when this == Terminated => onTerminated(),
            _ when this == Error => onError(),
            _ => otherwise(Value)
        };

    public void Match(Action onActivating,
        Action onActive,
        Action onConnected,
        Action onPendingClientReconnection,
        Action onReconnecting,
        Action onTerminating,
        Action onTerminated,
        Action onError,
        Action<string> otherwise)
    {
        if (this == Activating) onActivating();
        else if (this == Active) onActive();
        else if (this == Connected) onConnected();
        else if (this == PendingClientReconnection) onPendingClientReconnection();
        else if (this == Reconnecting) onReconnecting();
        else if (this == Terminating) onTerminating();
        else if (this == Terminated) onTerminated();
        else if (this == Error) onError();
        else otherwise(Value);
    }
}
