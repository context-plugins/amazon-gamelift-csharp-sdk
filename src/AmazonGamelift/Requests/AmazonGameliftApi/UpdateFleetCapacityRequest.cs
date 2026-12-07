using AmazonGamelift.Models.Enums;

namespace AmazonGamelift.Requests.AmazonGameliftApi;

/// <summary>
/// The inputs of the UpdateFleetCapacity operation.
/// </summary>
public sealed record UpdateFleetCapacityRequest
{
    public required XAmzTargetUpdateFleetCapacity XAmzTarget { get; init; }
}
