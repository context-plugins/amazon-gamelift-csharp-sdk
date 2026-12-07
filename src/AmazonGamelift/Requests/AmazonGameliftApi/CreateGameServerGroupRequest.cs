using AmazonGamelift.Models.Enums;

namespace AmazonGamelift.Requests.AmazonGameliftApi;

/// <summary>
/// The inputs of the CreateGameServerGroup operation.
/// </summary>
public sealed record CreateGameServerGroupRequest
{
    public required XAmzTargetCreateGameServerGroup XAmzTarget { get; init; }
}
