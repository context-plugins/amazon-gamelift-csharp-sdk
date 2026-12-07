using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

/// <summary>
/// The current status of the container fleet. PENDING -- A new container fleet has been requested. CREATING -- A new container fleet resource is being created. CREATED -- A new container fleet resource has been created. No fleet instances have been deployed. ACTIVATING -- New container fleet instances are being deployed. ACTIVE -- The container fleet has been deployed and is ready to host game sessions. UPDATING -- The container fleet is being updated. A deployment is in progress. EXPIRED -- The container fleet has been expired. The fleet is scaled down to zero instances and cannot host new game
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusAmazonGameLiftContainerFleetApi>))]
public sealed class StatusAmazonGameLiftContainerFleetApi : OpenStringEnum<StatusAmazonGameLiftContainerFleetApi>
{
    private StatusAmazonGameLiftContainerFleetApi(string value) : base(value)
    {
    }

    public static readonly StatusAmazonGameLiftContainerFleetApi Pending = new("PENDING");

    public static readonly StatusAmazonGameLiftContainerFleetApi Creating = new("CREATING");

    public static readonly StatusAmazonGameLiftContainerFleetApi Created = new("CREATED");

    public static readonly StatusAmazonGameLiftContainerFleetApi Activating = new("ACTIVATING");

    public static readonly StatusAmazonGameLiftContainerFleetApi Active = new("ACTIVE");

    public static readonly StatusAmazonGameLiftContainerFleetApi Updating = new("UPDATING");

    public static readonly StatusAmazonGameLiftContainerFleetApi Deleting = new("DELETING");

    public static readonly StatusAmazonGameLiftContainerFleetApi Expired = new("EXPIRED");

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
