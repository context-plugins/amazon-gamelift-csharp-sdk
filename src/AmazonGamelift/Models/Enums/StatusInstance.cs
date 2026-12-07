using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

/// <summary>
/// Current status of the instance. Possible statuses include the following: PENDING -- The instance is in the process of being created and launching server processes as defined in the fleet's run-time configuration. ACTIVE -- The instance has been successfully created and at least one server process has successfully launched and reported back to Amazon GameLift Servers that it is ready to host a game session. The instance is now considered ready to host game sessions. TERMINATING -- The instance is in the process of shutting down. This may happen to reduce capacity during a scaling down event or
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusInstance>))]
public sealed class StatusInstance : OpenStringEnum<StatusInstance>
{
    private StatusInstance(string value) : base(value)
    {
    }

    public static readonly StatusInstance Pending = new("PENDING");

    public static readonly StatusInstance Active = new("ACTIVE");

    public static readonly StatusInstance Terminating = new("TERMINATING");

    public TResult Match<TResult>(Func<TResult> onPending,
        Func<TResult> onActive,
        Func<TResult> onTerminating,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Pending => onPending(),
            _ when this == Active => onActive(),
            _ when this == Terminating => onTerminating(),
            _ => otherwise(Value)
        };

    public void Match(Action onPending, Action onActive, Action onTerminating, Action<string> otherwise)
    {
        if (this == Pending) onPending();
        else if (this == Active) onActive();
        else if (this == Terminating) onTerminating();
        else otherwise(Value);
    }
}
