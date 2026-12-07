using AmazonGamelift.Models.Enums;

namespace AmazonGamelift.Requests.AmazonGameliftApi;

/// <summary>
/// The inputs of the DescribeGameServer operation.
/// </summary>
public sealed record DescribeGameServerRequest
{
    public required XAmzTargetDescribeGameServer XAmzTarget { get; init; }
}
