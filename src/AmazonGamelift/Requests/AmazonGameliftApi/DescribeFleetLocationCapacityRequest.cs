using AmazonGamelift.Models.Enums;

namespace AmazonGamelift.Requests.AmazonGameliftApi;

/// <summary>
/// The inputs of the DescribeFleetLocationCapacity operation.
/// </summary>
public sealed record DescribeFleetLocationCapacityRequest
{
    public required XAmzTargetDescribeFleetLocationCapacity XAmzTarget { get; init; }
}
