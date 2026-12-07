using AmazonGamelift.Models.Enums;

namespace AmazonGamelift.Requests.AmazonGameliftApi;

/// <summary>
/// The inputs of the StopGameSessionPlacement operation.
/// </summary>
public sealed record StopGameSessionPlacementRequest
{
    public required XAmzTargetStopGameSessionPlacement XAmzTarget { get; init; }
}
