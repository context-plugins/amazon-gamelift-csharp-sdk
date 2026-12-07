using AmazonGamelift.Models.Enums;

namespace AmazonGamelift.Requests.ContainerFleetApi;

/// <summary>
/// The inputs of the DeleteContainerFleet operation.
/// </summary>
public sealed record DeleteContainerFleetRequest
{
    public required XAmzTargetDeleteContainerFleet XAmzTarget { get; init; }
}
