using AmazonGamelift.Models.Enums;

namespace AmazonGamelift.Requests.AmazonGameliftApi;

/// <summary>
/// The inputs of the DescribeGameServerGroup operation.
/// </summary>
public sealed record DescribeGameServerGroupRequest
{
    public required XAmzTargetDescribeGameServerGroup XAmzTarget { get; init; }
}
