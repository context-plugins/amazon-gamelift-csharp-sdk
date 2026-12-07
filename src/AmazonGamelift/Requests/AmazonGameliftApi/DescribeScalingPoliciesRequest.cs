using AmazonGamelift.Models.Enums;

namespace AmazonGamelift.Requests.AmazonGameliftApi;

/// <summary>
/// The inputs of the DescribeScalingPolicies operation.
/// </summary>
public sealed record DescribeScalingPoliciesRequest
{
    public required XAmzTargetDescribeScalingPolicies XAmzTarget { get; init; }
}
