using AmazonGamelift.Models.Enums;

namespace AmazonGamelift.Requests.AmazonGameliftApi;

/// <summary>
/// The inputs of the SuspendGameServerGroup operation.
/// </summary>
public sealed record SuspendGameServerGroupRequest
{
    public required XAmzTargetSuspendGameServerGroup XAmzTarget { get; init; }
}
