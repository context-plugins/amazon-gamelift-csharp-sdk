using AmazonGamelift.Models.Enums;

namespace AmazonGamelift.Requests.ContainerGroupDefinitionApi;

/// <summary>
/// The inputs of the ListContainerGroupDefinitions operation.
/// </summary>
public sealed record ListContainerGroupDefinitionsRequest
{
    public required XAmzTargetListContainerGroupDefinitions XAmzTarget { get; init; }
}
