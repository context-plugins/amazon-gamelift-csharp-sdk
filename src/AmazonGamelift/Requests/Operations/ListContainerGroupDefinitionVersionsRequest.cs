using AmazonGamelift.Models.Enums;

namespace AmazonGamelift.Requests.Operations;

/// <summary>
/// The inputs of the ListContainerGroupDefinitionVersions operation.
/// </summary>
public sealed record ListContainerGroupDefinitionVersionsRequest
{
    public required XAmzTargetListContainerGroupDefinitionVersions XAmzTarget { get; init; }
}
