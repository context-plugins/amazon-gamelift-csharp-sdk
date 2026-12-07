using AmazonGamelift.Models.Enums;

namespace AmazonGamelift.Requests.AmazonGameliftApi;

/// <summary>
/// The inputs of the StartFleetActions operation.
/// </summary>
public sealed record StartFleetActionsRequest
{
    public required XAmzTargetStartFleetActions XAmzTarget { get; init; }
}
