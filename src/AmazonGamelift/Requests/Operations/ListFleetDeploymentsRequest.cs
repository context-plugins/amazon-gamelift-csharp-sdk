using AmazonGamelift.Models.Enums;

namespace AmazonGamelift.Requests.Operations;

/// <summary>
/// The inputs of the ListFleetDeployments operation.
/// </summary>
public sealed record ListFleetDeploymentsRequest
{
    public required XAmzTargetListFleetDeployments XAmzTarget { get; init; }
}
