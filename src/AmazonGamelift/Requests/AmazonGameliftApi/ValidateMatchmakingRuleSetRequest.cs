using AmazonGamelift.Models.Enums;

namespace AmazonGamelift.Requests.AmazonGameliftApi;

/// <summary>
/// The inputs of the ValidateMatchmakingRuleSet operation.
/// </summary>
public sealed record ValidateMatchmakingRuleSetRequest
{
    public required XAmzTargetValidateMatchmakingRuleSet XAmzTarget { get; init; }
}
