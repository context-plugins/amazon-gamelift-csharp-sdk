using AmazonGamelift.Models.Enums;

namespace AmazonGamelift.Requests.Operations;

/// <summary>
/// The inputs of the SuspendGameServerGroup2 operation.
/// </summary>
public sealed record SuspendGameServerGroup2Request
{
    public required XAmzTargetSuspendGameServerGroup XAmzTarget { get; init; }
}
