using AmazonGamelift.Models.Enums;

namespace AmazonGamelift.Requests.AmazonGameliftApi;

/// <summary>
/// The inputs of the UpdateGameServer operation.
/// </summary>
public sealed record UpdateGameServerRequest
{
    public required XAmzTargetUpdateGameServer XAmzTarget { get; init; }
}
