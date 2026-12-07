using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

/// <summary>
/// Current status of the player session. Possible player session statuses include the following: RESERVED -- The player session request has been received, but the player has not yet connected to the server process and/or been validated. ACTIVE -- The player has been validated by the server process and is currently connected. COMPLETED -- The player connection has been dropped. TIMEDOUT -- A player session request was received, but the player did not connect and/or was not validated within the timeout limit (60 seconds).
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusPlayerSession>))]
public sealed class StatusPlayerSession : OpenStringEnum<StatusPlayerSession>
{
    private StatusPlayerSession(string value) : base(value)
    {
    }

    public static readonly StatusPlayerSession Reserved = new("RESERVED");

    public static readonly StatusPlayerSession Active = new("ACTIVE");

    public static readonly StatusPlayerSession Completed = new("COMPLETED");

    public static readonly StatusPlayerSession Timedout = new("TIMEDOUT");

    public TResult Match<TResult>(Func<TResult> onReserved,
        Func<TResult> onActive,
        Func<TResult> onCompleted,
        Func<TResult> onTimedout,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Reserved => onReserved(),
            _ when this == Active => onActive(),
            _ when this == Completed => onCompleted(),
            _ when this == Timedout => onTimedout(),
            _ => otherwise(Value)
        };

    public void Match(Action onReserved,
        Action onActive,
        Action onCompleted,
        Action onTimedout,
        Action<string> otherwise)
    {
        if (this == Reserved) onReserved();
        else if (this == Active) onActive();
        else if (this == Completed) onCompleted();
        else if (this == Timedout) onTimedout();
        else otherwise(Value);
    }
}
