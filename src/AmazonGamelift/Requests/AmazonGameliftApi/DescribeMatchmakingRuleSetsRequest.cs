using AmazonGamelift.Models.Enums;

namespace AmazonGamelift.Requests.AmazonGameliftApi;

/// <summary>
/// The inputs of the DescribeMatchmakingRuleSets operation.
/// </summary>
public sealed record DescribeMatchmakingRuleSetsRequest
{
    public required XAmzTargetDescribeMatchmakingRuleSets XAmzTarget { get; init; }
}
