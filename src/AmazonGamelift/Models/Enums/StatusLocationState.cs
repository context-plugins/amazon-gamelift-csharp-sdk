using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

/// <summary>
/// The life-cycle status of a fleet location.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusLocationState>))]
public sealed class StatusLocationState : OpenStringEnum<StatusLocationState>
{
    private StatusLocationState(string value) : base(value)
    {
    }

    public static readonly StatusLocationState New = new("NEW");

    public static readonly StatusLocationState Downloading = new("DOWNLOADING");

    public static readonly StatusLocationState Validating = new("VALIDATING");

    public static readonly StatusLocationState Building = new("BUILDING");

    public static readonly StatusLocationState Activating = new("ACTIVATING");

    public static readonly StatusLocationState Active = new("ACTIVE");

    public static readonly StatusLocationState Deleting = new("DELETING");

    public static readonly StatusLocationState Error = new("ERROR");

    public static readonly StatusLocationState Terminated = new("TERMINATED");

    public static readonly StatusLocationState NotFound = new("NOT_FOUND");

    public static readonly StatusLocationState Expired = new("EXPIRED");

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
