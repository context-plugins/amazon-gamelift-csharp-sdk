using AmazonGamelift.Models.Enums;

namespace AmazonGamelift.Requests.ContainerFleetApi;

/// <summary>
/// The inputs of the UpdateContainerFleet operation.
/// </summary>
public sealed record UpdateContainerFleetRequest
{
    public required XAmzTargetUpdateContainerFleet XAmzTarget { get; init; }
}
