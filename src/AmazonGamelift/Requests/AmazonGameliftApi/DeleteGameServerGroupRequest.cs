using AmazonGamelift.Models.Enums;

namespace AmazonGamelift.Requests.AmazonGameliftApi;

/// <summary>
/// The inputs of the DeleteGameServerGroup operation.
/// </summary>
public sealed record DeleteGameServerGroupRequest
{
    public required XAmzTargetDeleteGameServerGroup XAmzTarget { get; init; }
}
