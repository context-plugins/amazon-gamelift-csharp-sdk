using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

/// <summary>
/// Current status of the fleet. Possible fleet statuses include the following: NEW -- A new fleet resource has been defined and Amazon GameLift Servers has started creating the fleet. Desired instances is set to 1. DOWNLOADING/VALIDATING/BUILDING -- Amazon GameLift Servers is downloading the game server build, running install scripts, and then validating the build files. When complete, Amazon GameLift Servers launches a fleet instance. ACTIVATING -- Amazon GameLift Servers is launching a game server process and testing its connectivity with the Amazon GameLift Servers service. ACTIVE -- The fleet
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusFleetAttributes>))]
public sealed class StatusFleetAttributes : OpenStringEnum<StatusFleetAttributes>
{
    private StatusFleetAttributes(string value) : base(value)
    {
    }

    public static readonly StatusFleetAttributes New = new("NEW");

    public static readonly StatusFleetAttributes Downloading = new("DOWNLOADING");

    public static readonly StatusFleetAttributes Validating = new("VALIDATING");

    public static readonly StatusFleetAttributes Building = new("BUILDING");

    public static readonly StatusFleetAttributes Activating = new("ACTIVATING");

    public static readonly StatusFleetAttributes Active = new("ACTIVE");

    public static readonly StatusFleetAttributes Deleting = new("DELETING");

    public static readonly StatusFleetAttributes Error = new("ERROR");

    public static readonly StatusFleetAttributes Terminated = new("TERMINATED");

    public static readonly StatusFleetAttributes NotFound = new("NOT_FOUND");

    public static readonly StatusFleetAttributes Expired = new("EXPIRED");

    public TResult Match<TResult>(Func<TResult> onNew,
        Func<TResult> onDownloading,
        Func<TResult> onValidating,
        Func<TResult> onBuilding,
        Func<TResult> onActivating,
        Func<TResult> onActive,
        Func<TResult> onDeleting,
        Func<TResult> onError,
        Func<TResult> onTerminated,
        Func<TResult> onNotFound,
        Func<TResult> onExpired,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == New => onNew(),
            _ when this == Downloading => onDownloading(),
            _ when this == Validating => onValidating(),
            _ when this == Building => onBuilding(),
            _ when this == Activating => onActivating(),
            _ when this == Active => onActive(),
            _ when this == Deleting => onDeleting(),
            _ when this == Error => onError(),
            _ when this == Terminated => onTerminated(),
            _ when this == NotFound => onNotFound(),
            _ when this == Expired => onExpired(),
            _ => otherwise(Value)
        };

    public void Match(Action onNew,
        Action onDownloading,
        Action onValidating,
        Action onBuilding,
        Action onActivating,
        Action onActive,
        Action onDeleting,
        Action onError,
        Action onTerminated,
        Action onNotFound,
        Action onExpired,
        Action<string> otherwise)
    {
        if (this == New) onNew();
        else if (this == Downloading) onDownloading();
        else if (this == Validating) onValidating();
        else if (this == Building) onBuilding();
        else if (this == Activating) onActivating();
        else if (this == Active) onActive();
        else if (this == Deleting) onDeleting();
        else if (this == Error) onError();
        else if (this == Terminated) onTerminated();
        else if (this == NotFound) onNotFound();
        else if (this == Expired) onExpired();
        else otherwise(Value);
    }
}
