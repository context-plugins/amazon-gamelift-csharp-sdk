using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

/// <summary>
/// The current status of the stream group resource. Possible statuses include the following: ACTIVATING: The stream group is deploying and isn't ready to host streams. ACTIVE: The stream group is ready to host streams. ACTIVE_WITH_ERRORS: One or more locations in the stream group are in an error state. Verify the details of individual locations and remove any locations which are in error. DELETING: Amazon GameLift Streams is in the process of deleting the stream group. ERROR: An error occurred when the stream group deployed. See StatusReason (returned by CreateStreamGroup, GetStreamGroup, and Upd
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusUpdatinglocations>))]
public sealed class StatusUpdatinglocations : OpenStringEnum<StatusUpdatinglocations>
{
    private StatusUpdatinglocations(string value) : base(value)
    {
    }

    public static readonly StatusUpdatinglocations Activating = new("ACTIVATING");

    public static readonly StatusUpdatinglocations UpdatingLocations = new("UPDATING_LOCATIONS");

    public static readonly StatusUpdatinglocations Active = new("ACTIVE");

    public static readonly StatusUpdatinglocations ActiveWithErrors = new("ACTIVE_WITH_ERRORS");

    public static readonly StatusUpdatinglocations Error = new("ERROR");

    public static readonly StatusUpdatinglocations Deleting = new("DELETING");

    public static readonly StatusUpdatinglocations Expired = new("EXPIRED");

    public TResult Match<TResult>(Func<TResult> onActivating,
        Func<TResult> onUpdatingLocations,
        Func<TResult> onActive,
        Func<TResult> onActiveWithErrors,
        Func<TResult> onError,
        Func<TResult> onDeleting,
        Func<TResult> onExpired,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Activating => onActivating(),
            _ when this == UpdatingLocations => onUpdatingLocations(),
            _ when this == Active => onActive(),
            _ when this == ActiveWithErrors => onActiveWithErrors(),
            _ when this == Error => onError(),
            _ when this == Deleting => onDeleting(),
            _ when this == Expired => onExpired(),
            _ => otherwise(Value)
        };

    public void Match(Action onActivating,
        Action onUpdatingLocations,
        Action onActive,
        Action onActiveWithErrors,
        Action onError,
        Action onDeleting,
        Action onExpired,
        Action<string> otherwise)
    {
        if (this == Activating) onActivating();
        else if (this == UpdatingLocations) onUpdatingLocations();
        else if (this == Active) onActive();
        else if (this == ActiveWithErrors) onActiveWithErrors();
        else if (this == Error) onError();
        else if (this == Deleting) onDeleting();
        else if (this == Expired) onExpired();
        else otherwise(Value);
    }
}
