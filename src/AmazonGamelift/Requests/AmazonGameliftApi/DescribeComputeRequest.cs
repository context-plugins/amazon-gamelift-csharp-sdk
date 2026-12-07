using AmazonGamelift.Models.Enums;

namespace AmazonGamelift.Requests.AmazonGameliftApi;

/// <summary>
/// The inputs of the DescribeCompute operation.
/// </summary>
public sealed record DescribeComputeRequest
{
    public required XAmzTargetDescribeCompute XAmzTarget { get; init; }
}
