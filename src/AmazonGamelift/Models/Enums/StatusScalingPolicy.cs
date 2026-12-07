using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

/// <summary>
/// Current status of the scaling policy. The scaling policy can be in force only when in an ACTIVE status. Scaling policies can be suspended for individual fleets. If the policy is suspended for a fleet, the policy status does not change. ACTIVE -- The scaling policy can be used for auto-scaling a fleet. UPDATE_REQUESTED -- A request to update the scaling policy has been received. UPDATING -- A change is being made to the scaling policy. DELETE_REQUESTED -- A request to delete the scaling policy has been received. DELETING -- The scaling policy is being deleted. DELETED -- The scaling policy has
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusScalingPolicy>))]
public sealed class StatusScalingPolicy : OpenStringEnum<StatusScalingPolicy>
{
    private StatusScalingPolicy(string value) : base(value)
    {
    }

    public static readonly StatusScalingPolicy Active = new("ACTIVE");

    public static readonly StatusScalingPolicy UpdateRequested = new("UPDATE_REQUESTED");

    public static readonly StatusScalingPolicy Updating = new("UPDATING");

    public static readonly StatusScalingPolicy DeleteRequested = new("DELETE_REQUESTED");

    public static readonly StatusScalingPolicy Deleting = new("DELETING");

    public static readonly StatusScalingPolicy Deleted = new("DELETED");

    public static readonly StatusScalingPolicy Error = new("ERROR");

    public TResult Match<TResult>(Func<TResult> onActive,
        Func<TResult> onUpdateRequested,
        Func<TResult> onUpdating,
        Func<TResult> onDeleteRequested,
        Func<TResult> onDeleting,
        Func<TResult> onDeleted,
        Func<TResult> onError,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Active => onActive(),
            _ when this == UpdateRequested => onUpdateRequested(),
            _ when this == Updating => onUpdating(),
            _ when this == DeleteRequested => onDeleteRequested(),
            _ when this == Deleting => onDeleting(),
            _ when this == Deleted => onDeleted(),
            _ when this == Error => onError(),
            _ => otherwise(Value)
        };

    public void Match(Action onActive,
        Action onUpdateRequested,
        Action onUpdating,
        Action onDeleteRequested,
        Action onDeleting,
        Action onDeleted,
        Action onError,
        Action<string> otherwise)
    {
        if (this == Active) onActive();
        else if (this == UpdateRequested) onUpdateRequested();
        else if (this == Updating) onUpdating();
        else if (this == DeleteRequested) onDeleteRequested();
        else if (this == Deleting) onDeleting();
        else if (this == Deleted) onDeleted();
        else if (this == Error) onError();
        else otherwise(Value);
    }
}
