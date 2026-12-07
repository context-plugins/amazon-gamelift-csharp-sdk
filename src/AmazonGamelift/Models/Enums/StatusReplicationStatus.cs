using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

/// <summary>
/// The current status of the replication process.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusReplicationStatus>))]
public sealed class StatusReplicationStatus : OpenStringEnum<StatusReplicationStatus>
{
    private StatusReplicationStatus(string value) : base(value)
    {
    }

    public static readonly StatusReplicationStatus Replicating = new("REPLICATING");

    public static readonly StatusReplicationStatus Completed = new("COMPLETED");

    public TResult Match<TResult>(Func<TResult> onReplicating,
        Func<TResult> onCompleted,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Replicating => onReplicating(),
            _ when this == Completed => onCompleted(),
            _ => otherwise(Value)
        };

    public void Match(Action onReplicating, Action onCompleted, Action<string> otherwise)
    {
        if (this == Replicating) onReplicating();
        else if (this == Completed) onCompleted();
        else otherwise(Value);
    }
}
