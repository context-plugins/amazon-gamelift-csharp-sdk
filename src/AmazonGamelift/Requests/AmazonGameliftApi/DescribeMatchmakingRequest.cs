using AmazonGamelift.Models.Enums;

namespace AmazonGamelift.Requests.AmazonGameliftApi;

/// <summary>
/// The inputs of the DescribeMatchmaking operation.
/// </summary>
public sealed record DescribeMatchmakingRequest
{
    public required XAmzTargetDescribeMatchmaking XAmzTarget { get; init; }
}
