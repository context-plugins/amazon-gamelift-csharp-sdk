using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

/// <summary>
/// This value is set of locations, including their name, current status, and capacities. A location can be in one of the following states: ACTIVATING: Amazon GameLift Streams is preparing the location. You cannot stream from, scale the capacity of, or remove this location yet. ACTIVE: The location is provisioned with initial capacity. You can now stream from, scale the capacity of, or remove this location. ERROR: Amazon GameLift Streams failed to set up this location. The StatusReason field describes the error. You can remove this location and try to add it again. REMOVING: Amazon GameLift Stream
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusAmazonGameLiftOperationsApi>))]
public sealed class StatusAmazonGameLiftOperationsApi : OpenStringEnum<StatusAmazonGameLiftOperationsApi>
{
    private StatusAmazonGameLiftOperationsApi(string value) : base(value)
    {
    }

    public static readonly StatusAmazonGameLiftOperationsApi Activating = new("ACTIVATING");

    public static readonly StatusAmazonGameLiftOperationsApi Active = new("ACTIVE");

    public static readonly StatusAmazonGameLiftOperationsApi Error = new("ERROR");

    public static readonly StatusAmazonGameLiftOperationsApi Removing = new("REMOVING");

    public TResult Match<TResult>(Func<TResult> onActivating,
        Func<TResult> onActive,
        Func<TResult> onError,
        Func<TResult> onRemoving,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Activating => onActivating(),
            _ when this == Active => onActive(),
            _ when this == Error => onError(),
            _ when this == Removing => onRemoving(),
            _ => otherwise(Value)
        };

    public void Match(Action onActivating, Action onActive, Action onError, Action onRemoving, Action<string> otherwise)
    {
        if (this == Activating) onActivating();
        else if (this == Active) onActive();
        else if (this == Error) onError();
        else if (this == Removing) onRemoving();
        else otherwise(Value);
    }
}
