using AmazonGamelift.Models.Enums;

namespace AmazonGamelift.Requests.AmazonGameliftApi;

/// <summary>
/// The inputs of the DescribeFleetCapacity operation.
/// </summary>
public sealed record DescribeFleetCapacityRequest
{
    public required XAmzTargetDescribeFleetCapacity XAmzTarget { get; init; }
}
