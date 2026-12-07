using AmazonGamelift.Models.Enums;

namespace AmazonGamelift.Requests.AmazonGameliftApi;

/// <summary>
/// The inputs of the DescribeFleetLocationUtilization operation.
/// </summary>
public sealed record DescribeFleetLocationUtilizationRequest
{
    public required XAmzTargetDescribeFleetLocationUtilization XAmzTarget { get; init; }
}
