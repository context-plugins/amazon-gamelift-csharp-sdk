using AmazonGamelift.Models.Enums;

namespace AmazonGamelift.Requests.ContainerGroupDefinitionApi;

/// <summary>
/// The inputs of the UpdateContainerGroupDefinition operation.
/// </summary>
public sealed record UpdateContainerGroupDefinitionRequest
{
    public required XAmzTargetUpdateContainerGroupDefinition XAmzTarget { get; init; }
}
