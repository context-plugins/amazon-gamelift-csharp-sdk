using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

/// <summary>
/// A short description of the reason that the stream group is in ERROR status. The possible reasons can be one of the following: internalError: The request can't process right now because of an issue with the server. Try again later. noAvailableInstances: Amazon GameLift Streams does not currently have enough available capacity to fulfill your request. Wait a few minutes and retry the request as capacity can shift frequently. You can also try to make the request using a different stream class or in another region.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusReasonAmazonGameLiftStreamgroupsApi>))]
public sealed class StatusReasonAmazonGameLiftStreamgroupsApi : OpenStringEnum<StatusReasonAmazonGameLiftStreamgroupsApi>
{
    private StatusReasonAmazonGameLiftStreamgroupsApi(string value) : base(value)
    {
    }

    public static readonly StatusReasonAmazonGameLiftStreamgroupsApi InternalError = new("internalError");

    public static readonly StatusReasonAmazonGameLiftStreamgroupsApi NoAvailableInstances = new("noAvailableInstances");

    public TResult Match<TResult>(Func<TResult> onInternalError,
        Func<TResult> onNoAvailableInstances,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == InternalError => onInternalError(),
            _ when this == NoAvailableInstances => onNoAvailableInstances(),
            _ => otherwise(Value)
        };

    public void Match(Action onInternalError, Action onNoAvailableInstances, Action<string> otherwise)
    {
        if (this == InternalError) onInternalError();
        else if (this == NoAvailableInstances) onNoAvailableInstances();
        else otherwise(Value);
    }
}
