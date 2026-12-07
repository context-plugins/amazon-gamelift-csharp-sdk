using AmazonGamelift.Models.Enums;

namespace AmazonGamelift.Requests.AmazonGameliftApi;

/// <summary>
/// The inputs of the DescribeFleetUtilization operation.
/// </summary>
public sealed record DescribeFleetUtilizationRequest
{
    public required XAmzTargetDescribeFleetUtilization XAmzTarget { get; init; }
}
