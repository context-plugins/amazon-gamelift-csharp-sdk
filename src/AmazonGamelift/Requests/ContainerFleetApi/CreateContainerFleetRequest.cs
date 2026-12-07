using AmazonGamelift.Models.Enums;

namespace AmazonGamelift.Requests.ContainerFleetApi;

/// <summary>
/// The inputs of the CreateContainerFleet operation.
/// </summary>
public sealed record CreateContainerFleetRequest
{
    public required XAmzTargetAmazonGameLiftContainerFleetApi XAmzTarget { get; init; }
}
