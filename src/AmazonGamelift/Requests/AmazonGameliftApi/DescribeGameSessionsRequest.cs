using AmazonGamelift.Models.Enums;

namespace AmazonGamelift.Requests.AmazonGameliftApi;

/// <summary>
/// The inputs of the DescribeGameSessions operation.
/// </summary>
public sealed record DescribeGameSessionsRequest
{
    public required XAmzTargetDescribeGameSessions XAmzTarget { get; init; }
}
