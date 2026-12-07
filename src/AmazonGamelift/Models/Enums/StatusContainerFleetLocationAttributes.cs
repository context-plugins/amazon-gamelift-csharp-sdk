using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

/// <summary>
/// The status of fleet activity in the location. PENDING -- A new container fleet has been requested. CREATING -- A new container fleet resource is being created. CREATED -- A new container fleet resource has been created. No fleet instances have been deployed. ACTIVATING -- New container fleet instances are being deployed. ACTIVE -- The container fleet has been deployed and is ready to host game sessions. UPDATING -- The container fleet is being updated. A deployment is in progress. EXPIRED -- The container fleet has been expired. The fleet is scaled down to zero instances and cannot host new ga
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusContainerFleetLocationAttributes>))]
public sealed class StatusContainerFleetLocationAttributes : OpenStringEnum<StatusContainerFleetLocationAttributes>
{
    private StatusContainerFleetLocationAttributes(string value) : base(value)
    {
    }

    public static readonly StatusContainerFleetLocationAttributes Pending = new("PENDING");

    public static readonly StatusContainerFleetLocationAttributes Creating = new("CREATING");

    public static readonly StatusContainerFleetLocationAttributes Created = new("CREATED");

    public static readonly StatusContainerFleetLocationAttributes Activating = new("ACTIVATING");

    public static readonly StatusContainerFleetLocationAttributes Active = new("ACTIVE");

    public static readonly StatusContainerFleetLocationAttributes Updating = new("UPDATING");

    public static readonly StatusContainerFleetLocationAttributes Deleting = new("DELETING");

    public static readonly StatusContainerFleetLocationAttributes Expired = new("EXPIRED");

    public TResult Match<TResult>(Func<TResult> onPending,
        Func<TResult> onCreating,
        Func<TResult> onCreated,
        Func<TResult> onActivating,
        Func<TResult> onActive,
        Func<TResult> onUpdating,
        Func<TResult> onDeleting,
        Func<TResult> onExpired,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Pending => onPending(),
            _ when this == Creating => onCreating(),
            _ when this == Created => onCreated(),
            _ when this == Activating => onActivating(),
            _ when this == Active => onActive(),
            _ when this == Updating => onUpdating(),
            _ when this == Deleting => onDeleting(),
            _ when this == Expired => onExpired(),
            _ => otherwise(Value)
        };

    public void Match(Action onPending,
        Action onCreating,
        Action onCreated,
        Action onActivating,
        Action onActive,
        Action onUpdating,
        Action onDeleting,
        Action onExpired,
        Action<string> otherwise)
    {
        if (this == Pending) onPending();
        else if (this == Creating) onCreating();
        else if (this == Created) onCreated();
        else if (this == Activating) onActivating();
        else if (this == Active) onActive();
        else if (this == Updating) onUpdating();
        else if (this == Deleting) onDeleting();
        else if (this == Expired) onExpired();
        else otherwise(Value);
    }
}
