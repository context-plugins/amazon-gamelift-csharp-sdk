using AmazonGamelift.Models.Enums;

namespace AmazonGamelift.Requests.AmazonGameliftApi;

/// <summary>
/// The inputs of the DescribePlayerSessions operation.
/// </summary>
public sealed record DescribePlayerSessionsRequest
{
    public required XAmzTargetDescribePlayerSessions XAmzTarget { get; init; }
}
