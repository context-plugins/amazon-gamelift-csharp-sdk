using AmazonGamelift.Models.Enums;

namespace AmazonGamelift.Requests.ContainerGroupDefinitionApi;

/// <summary>
/// The inputs of the DescribeContainerGroupDefinition operation.
/// </summary>
public sealed record DescribeContainerGroupDefinitionRequest
{
    public required XAmzTargetDescribeContainerGroupDefinition XAmzTarget { get; init; }
}
