using AmazonGamelift.Models.Enums;

namespace AmazonGamelift.Requests.AmazonGameliftApi;

/// <summary>
/// The inputs of the DescribeInstances operation.
/// </summary>
public sealed record DescribeInstancesRequest
{
    public required XAmzTargetDescribeInstances XAmzTarget { get; init; }
}
