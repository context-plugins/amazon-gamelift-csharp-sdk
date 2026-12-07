using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

/// <summary>
/// Scaling policy status to filter results on. A scaling policy is only in force when in an ACTIVE status. ACTIVE -- The scaling policy is currently in force. UPDATEREQUESTED -- A request to update the scaling policy has been received. UPDATING -- A change is being made to the scaling policy. DELETEREQUESTED -- A request to delete the scaling policy has been received. DELETING -- The scaling policy is being deleted. DELETED -- The scaling policy has been deleted. ERROR -- An error occurred in creating the policy. It should be removed and recreated.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusFilter>))]
public sealed class StatusFilter : OpenStringEnum<StatusFilter>
{
    private StatusFilter(string value) : base(value)
    {
    }

    public static readonly StatusFilter Active = new("ACTIVE");

    public static readonly StatusFilter UpdateRequested = new("UPDATE_REQUESTED");

    public static readonly StatusFilter Updating = new("UPDATING");

    public static readonly StatusFilter DeleteRequested = new("DELETE_REQUESTED");

    public static readonly StatusFilter Deleting = new("DELETING");

    public static readonly StatusFilter Deleted = new("DELETED");

    public static readonly StatusFilter Error = new("ERROR");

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
