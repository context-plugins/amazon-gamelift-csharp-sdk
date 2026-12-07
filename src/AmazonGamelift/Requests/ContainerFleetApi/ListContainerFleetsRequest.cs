using AmazonGamelift.Models.Enums;

namespace AmazonGamelift.Requests.ContainerFleetApi;

/// <summary>
/// The inputs of the ListContainerFleets operation.
/// </summary>
public sealed record ListContainerFleetsRequest
{
    public required XAmzTargetListContainerFleets XAmzTarget { get; init; }
}
