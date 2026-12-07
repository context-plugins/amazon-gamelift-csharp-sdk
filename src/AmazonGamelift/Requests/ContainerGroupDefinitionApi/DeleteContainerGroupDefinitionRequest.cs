using AmazonGamelift.Models.Enums;

namespace AmazonGamelift.Requests.ContainerGroupDefinitionApi;

/// <summary>
/// The inputs of the DeleteContainerGroupDefinition operation.
/// </summary>
public sealed record DeleteContainerGroupDefinitionRequest
{
    public required XAmzTargetDeleteContainerGroupDefinition XAmzTarget { get; init; }
}
