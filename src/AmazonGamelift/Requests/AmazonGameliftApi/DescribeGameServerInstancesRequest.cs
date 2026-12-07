using AmazonGamelift.Models.Enums;

namespace AmazonGamelift.Requests.AmazonGameliftApi;

/// <summary>
/// The inputs of the DescribeGameServerInstances operation.
/// </summary>
public sealed record DescribeGameServerInstancesRequest
{
    public required XAmzTargetDescribeGameServerInstances XAmzTarget { get; init; }
}
