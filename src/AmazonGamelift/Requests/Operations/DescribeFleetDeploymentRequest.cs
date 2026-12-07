using AmazonGamelift.Models.Enums;

namespace AmazonGamelift.Requests.Operations;

/// <summary>
/// The inputs of the DescribeFleetDeployment operation.
/// </summary>
public sealed record DescribeFleetDeploymentRequest
{
    public required XAmzTargetDescribeFleetDeployment XAmzTarget { get; init; }
}
