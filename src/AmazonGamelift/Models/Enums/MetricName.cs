using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

/// <summary>
/// Name of the Amazon GameLift Servers-defined metric that is used to trigger a scaling adjustment. For detailed descriptions of fleet metrics, see Monitor Amazon GameLift Servers with Amazon CloudWatch. ActivatingGameSessions -- Game sessions in the process of being created. ActiveGameSessions -- Game sessions that are currently running. ActiveInstances -- Fleet instances that are currently running at least one game session. AvailableGameSessions -- Additional game sessions that a fleet could host simultaneously, given current capacity. AvailablePlayerSessions -- Empty player slots in currently
/// </summary>
[JsonConverter(typeof(StringEnumConverter<MetricName>))]
public sealed class MetricName : OpenStringEnum<MetricName>
{
    private MetricName(string value) : base(value)
    {
    }

    public static readonly MetricName ActivatingGameSessions = new("ActivatingGameSessions");

    public static readonly MetricName ActiveGameSessions = new("ActiveGameSessions");

    public static readonly MetricName ActiveInstances = new("ActiveInstances");

    public static readonly MetricName AvailableGameSessions = new("AvailableGameSessions");

    public static readonly MetricName AvailablePlayerSessions = new("AvailablePlayerSessions");

    public static readonly MetricName CurrentPlayerSessions = new("CurrentPlayerSessions");

    public static readonly MetricName IdleInstances = new("IdleInstances");

    public static readonly MetricName PercentAvailableGameSessions = new("PercentAvailableGameSessions");

    public static readonly MetricName PercentIdleInstances = new("PercentIdleInstances");

    public static readonly MetricName QueueDepth = new("QueueDepth");

    public static readonly MetricName WaitTime = new("WaitTime");

    public static readonly MetricName ConcurrentActivatableGameSessions = new("ConcurrentActivatableGameSessions");

    public TResult Match<TResult>(Func<TResult> onActivatingGameSessions,
        Func<TResult> onActiveGameSessions,
        Func<TResult> onActiveInstances,
        Func<TResult> onAvailableGameSessions,
        Func<TResult> onAvailablePlayerSessions,
        Func<TResult> onCurrentPlayerSessions,
        Func<TResult> onIdleInstances,
        Func<TResult> onPercentAvailableGameSessions,
        Func<TResult> onPercentIdleInstances,
        Func<TResult> onQueueDepth,
        Func<TResult> onWaitTime,
        Func<TResult> onConcurrentActivatableGameSessions,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ActivatingGameSessions => onActivatingGameSessions(),
            _ when this == ActiveGameSessions => onActiveGameSessions(),
            _ when this == ActiveInstances => onActiveInstances(),
            _ when this == AvailableGameSessions => onAvailableGameSessions(),
            _ when this == AvailablePlayerSessions => onAvailablePlayerSessions(),
            _ when this == CurrentPlayerSessions => onCurrentPlayerSessions(),
            _ when this == IdleInstances => onIdleInstances(),
            _ when this == PercentAvailableGameSessions => onPercentAvailableGameSessions(),
            _ when this == PercentIdleInstances => onPercentIdleInstances(),
            _ when this == QueueDepth => onQueueDepth(),
            _ when this == WaitTime => onWaitTime(),
            _ when this == ConcurrentActivatableGameSessions => onConcurrentActivatableGameSessions(),
            _ => otherwise(Value)
        };

    public void Match(Action onActivatingGameSessions,
        Action onActiveGameSessions,
        Action onActiveInstances,
        Action onAvailableGameSessions,
        Action onAvailablePlayerSessions,
        Action onCurrentPlayerSessions,
        Action onIdleInstances,
        Action onPercentAvailableGameSessions,
        Action onPercentIdleInstances,
        Action onQueueDepth,
        Action onWaitTime,
        Action onConcurrentActivatableGameSessions,
        Action<string> otherwise)
    {
        if (this == ActivatingGameSessions) onActivatingGameSessions();
        else if (this == ActiveGameSessions) onActiveGameSessions();
        else if (this == ActiveInstances) onActiveInstances();
        else if (this == AvailableGameSessions) onAvailableGameSessions();
        else if (this == AvailablePlayerSessions) onAvailablePlayerSessions();
        else if (this == CurrentPlayerSessions) onCurrentPlayerSessions();
        else if (this == IdleInstances) onIdleInstances();
        else if (this == PercentAvailableGameSessions) onPercentAvailableGameSessions();
        else if (this == PercentIdleInstances) onPercentIdleInstances();
        else if (this == QueueDepth) onQueueDepth();
        else if (this == WaitTime) onWaitTime();
        else if (this == ConcurrentActivatableGameSessions) onConcurrentActivatableGameSessions();
        else otherwise(Value);
    }
}
