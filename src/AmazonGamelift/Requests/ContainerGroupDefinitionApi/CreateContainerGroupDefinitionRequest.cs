using AmazonGamelift.Models.Enums;

namespace AmazonGamelift.Requests.ContainerGroupDefinitionApi;

/// <summary>
/// The inputs of the CreateContainerGroupDefinition operation.
/// </summary>
public sealed record CreateContainerGroupDefinitionRequest
{
    public required XAmzTargetAmazonGameLiftContainerGroupDefinitionApi XAmzTarget { get; init; }
}
