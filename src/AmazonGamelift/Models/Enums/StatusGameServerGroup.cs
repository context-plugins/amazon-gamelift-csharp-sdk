using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

/// <summary>
/// The current status of the game server group. Possible statuses include: NEW - Amazon GameLift Servers FleetIQ has validated the CreateGameServerGroup() request. ACTIVATING - Amazon GameLift Servers FleetIQ is setting up a game server group, which includes creating an Auto Scaling group in your Amazon Web Services account. ACTIVE - The game server group has been successfully created. DELETE_SCHEDULED - A request to delete the game server group has been received. DELETING - Amazon GameLift Servers FleetIQ has received a valid DeleteGameServerGroup() request and is processing it. Amazon GameLift
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusGameServerGroup>))]
public sealed class StatusGameServerGroup : OpenStringEnum<StatusGameServerGroup>
{
    private StatusGameServerGroup(string value) : base(value)
    {
    }

    public static readonly StatusGameServerGroup New = new("NEW");

    public static readonly StatusGameServerGroup Activating = new("ACTIVATING");

    public static readonly StatusGameServerGroup Active = new("ACTIVE");

    public static readonly StatusGameServerGroup DeleteScheduled = new("DELETE_SCHEDULED");

    public static readonly StatusGameServerGroup Deleting = new("DELETING");

    public static readonly StatusGameServerGroup Deleted = new("DELETED");

    public static readonly StatusGameServerGroup Error = new("ERROR");

    public TResult Match<TResult>(Func<TResult> onNew,
        Func<TResult> onActivating,
        Func<TResult> onActive,
        Func<TResult> onDeleteScheduled,
        Func<TResult> onDeleting,
        Func<TResult> onDeleted,
        Func<TResult> onError,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == New => onNew(),
            _ when this == Activating => onActivating(),
            _ when this == Active => onActive(),
            _ when this == DeleteScheduled => onDeleteScheduled(),
            _ when this == Deleting => onDeleting(),
            _ when this == Deleted => onDeleted(),
            _ when this == Error => onError(),
            _ => otherwise(Value)
        };

    public void Match(Action onNew,
        Action onActivating,
        Action onActive,
        Action onDeleteScheduled,
        Action onDeleting,
        Action onDeleted,
        Action onError,
        Action<string> otherwise)
    {
        if (this == New) onNew();
        else if (this == Activating) onActivating();
        else if (this == Active) onActive();
        else if (this == DeleteScheduled) onDeleteScheduled();
        else if (this == Deleting) onDeleting();
        else if (this == Deleted) onDeleted();
        else if (this == Error) onError();
        else otherwise(Value);
    }
}
