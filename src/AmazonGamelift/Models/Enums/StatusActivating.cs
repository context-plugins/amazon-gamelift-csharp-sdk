using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

/// <summary>
/// The current status of the stream session. A stream session is ready for a client to connect when in ACTIVE status. ACTIVATING: The stream session is starting and preparing to stream. ACTIVE: The stream session is ready and waiting for a client connection. A client has ConnectionTimeoutSeconds (specified in StartStreamSession) from when the session reaches ACTIVE state to establish a connection. If no client connects within this timeframe, the session automatically terminates. CONNECTED: The stream session has a connected client. A session will automatically terminate if there is no user input
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusActivating>))]
public sealed class StatusActivating : OpenStringEnum<StatusActivating>
{
    private StatusActivating(string value) : base(value)
    {
    }

    public static readonly StatusActivating Activating = new("ACTIVATING");

    public static readonly StatusActivating Active = new("ACTIVE");

    public static readonly StatusActivating Connected = new("CONNECTED");

    public static readonly StatusActivating PendingClientReconnection = new("PENDING_CLIENT_RECONNECTION");

    public static readonly StatusActivating Reconnecting = new("RECONNECTING");

    public static readonly StatusActivating Terminating = new("TERMINATING");

    public static readonly StatusActivating Terminated = new("TERMINATED");

    public static readonly StatusActivating Error = new("ERROR");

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
