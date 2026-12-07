using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

/// <summary>
/// Provides additional information about game session status. INTERRUPTED -- The game session was hosted on an EC2 Spot instance that was reclaimed, causing the active game session to be stopped. TRIGGERED_ON_PROCESS_TERMINATE – The game session was stopped by calling TerminateGameSession with the termination mode TRIGGER_ON_PROCESS_TERMINATE. FORCE_TERMINATED – The game session was stopped by calling TerminateGameSession with the termination mode FORCE_TERMINATE.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusReason>))]
public sealed class StatusReason : OpenStringEnum<StatusReason>
{
    private StatusReason(string value) : base(value)
    {
    }

    public static readonly StatusReason Interrupted = new("INTERRUPTED");

    public static readonly StatusReason TriggeredOnProcessTerminate = new("TRIGGERED_ON_PROCESS_TERMINATE");

    public static readonly StatusReason ForceTerminated = new("FORCE_TERMINATED");

    public TResult Match<TResult>(Func<TResult> onInterrupted,
        Func<TResult> onTriggeredOnProcessTerminate,
        Func<TResult> onForceTerminated,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Interrupted => onInterrupted(),
            _ when this == TriggeredOnProcessTerminate => onTriggeredOnProcessTerminate(),
            _ when this == ForceTerminated => onForceTerminated(),
            _ => otherwise(Value)
        };

    public void Match(Action onInterrupted,
        Action onTriggeredOnProcessTerminate,
        Action onForceTerminated,
        Action<string> otherwise)
    {
        if (this == Interrupted) onInterrupted();
        else if (this == TriggeredOnProcessTerminate) onTriggeredOnProcessTerminate();
        else if (this == ForceTerminated) onForceTerminated();
        else otherwise(Value);
    }
}
