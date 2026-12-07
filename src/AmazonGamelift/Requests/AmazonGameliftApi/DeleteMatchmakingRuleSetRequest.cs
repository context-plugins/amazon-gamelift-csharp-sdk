using AmazonGamelift.Models.Enums;

namespace AmazonGamelift.Requests.AmazonGameliftApi;

/// <summary>
/// The inputs of the DeleteMatchmakingRuleSet operation.
/// </summary>
public sealed record DeleteMatchmakingRuleSetRequest
{
    public required XAmzTargetDeleteMatchmakingRuleSet XAmzTarget { get; init; }
}
