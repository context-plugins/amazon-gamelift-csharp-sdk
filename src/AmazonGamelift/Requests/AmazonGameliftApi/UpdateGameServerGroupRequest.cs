using AmazonGamelift.Models.Enums;

namespace AmazonGamelift.Requests.AmazonGameliftApi;

/// <summary>
/// The inputs of the UpdateGameServerGroup operation.
/// </summary>
public sealed record UpdateGameServerGroupRequest
{
    public required XAmzTargetUpdateGameServerGroup XAmzTarget { get; init; }
}
