using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

/// <summary>
/// The status of fleet activity updates to the location. The status PENDING_UPDATE indicates that StopFleetActions or StartFleetActions has been requested but the update has not yet been completed for the location.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<UpdateStatus>))]
public sealed class UpdateStatus : OpenStringEnum<UpdateStatus>
{
    private UpdateStatus(string value) : base(value)
    {
    }

    public static readonly UpdateStatus PendingUpdate = new("PENDING_UPDATE");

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
