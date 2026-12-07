using AmazonGamelift.Models.Enums;

namespace AmazonGamelift.Requests.AmazonGameliftApi;

/// <summary>
/// The inputs of the DescribeEc2InstanceLimits operation.
/// </summary>
public sealed record DescribeEc2InstanceLimitsRequest
{
    public required XAmzTargetDescribeEc2InstanceLimits XAmzTarget { get; init; }
}
