using AmazonGamelift.Models.Enums;

namespace AmazonGamelift.Requests.ContainerFleetApi;

/// <summary>
/// The inputs of the DescribeContainerFleet operation.
/// </summary>
public sealed record DescribeContainerFleetRequest
{
    public required XAmzTargetDescribeContainerFleet XAmzTarget { get; init; }
}
