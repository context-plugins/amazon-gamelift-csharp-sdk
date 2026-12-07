using AmazonGamelift.Models.Enums;

namespace AmazonGamelift.Requests.AmazonGameliftApi;

/// <summary>
/// The inputs of the DescribeGameSessionQueues operation.
/// </summary>
public sealed record DescribeGameSessionQueuesRequest
{
    public required XAmzTargetDescribeGameSessionQueues XAmzTarget { get; init; }
}
