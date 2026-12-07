using AmazonGamelift.Models.Enums;

namespace AmazonGamelift.Requests.AmazonGameliftApi;

/// <summary>
/// The inputs of the StopFleetActions operation.
/// </summary>
public sealed record StopFleetActionsRequest
{
    public required XAmzTargetStopFleetActions XAmzTarget { get; init; }
}
