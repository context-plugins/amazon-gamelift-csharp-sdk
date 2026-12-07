using AmazonGamelift.Models.Enums;

namespace AmazonGamelift.Requests.AmazonGameliftApi;

/// <summary>
/// The inputs of the StartGameSessionPlacement operation.
/// </summary>
public sealed record StartGameSessionPlacementRequest
{
    public required XAmzTargetStartGameSessionPlacement XAmzTarget { get; init; }
}
