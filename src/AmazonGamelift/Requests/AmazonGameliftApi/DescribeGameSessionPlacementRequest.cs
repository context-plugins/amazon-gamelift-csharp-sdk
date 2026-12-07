using AmazonGamelift.Models.Enums;

namespace AmazonGamelift.Requests.AmazonGameliftApi;

/// <summary>
/// The inputs of the DescribeGameSessionPlacement operation.
/// </summary>
public sealed record DescribeGameSessionPlacementRequest
{
    public required XAmzTargetDescribeGameSessionPlacement XAmzTarget { get; init; }
}
