using AmazonGamelift.Models.Enums;

namespace AmazonGamelift.Requests.AmazonGameliftApi;

/// <summary>
/// The inputs of the CreateMatchmakingRuleSet operation.
/// </summary>
public sealed record CreateMatchmakingRuleSetRequest
{
    public required XAmzTargetCreateMatchmakingRuleSet XAmzTarget { get; init; }
}
