using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

/// <summary>
/// The current status of the fleet's scaling policies in a requested fleet location. The status PENDING_UPDATE indicates that an update was requested for the fleet but has not yet been completed for the location.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<UpdateStatusScalingPolicy>))]
public sealed class UpdateStatusScalingPolicy : OpenStringEnum<UpdateStatusScalingPolicy>
{
    private UpdateStatusScalingPolicy(string value) : base(value)
    {
    }

    public static readonly UpdateStatusScalingPolicy PendingUpdate = new("PENDING_UPDATE");

    public TResult Match<TResult>(Func<TResult> onPendingUpdate, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == PendingUpdate => onPendingUpdate(),
            _ => otherwise(Value)
        };

    public void Match(Action onPendingUpdate, Action<string> otherwise)
    {
        if (this == PendingUpdate) onPendingUpdate();
        else otherwise(Value);
    }
}
