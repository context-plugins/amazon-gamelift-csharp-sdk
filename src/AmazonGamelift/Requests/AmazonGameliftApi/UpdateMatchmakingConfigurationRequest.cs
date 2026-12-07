using AmazonGamelift.Models.Enums;

namespace AmazonGamelift.Requests.AmazonGameliftApi;

/// <summary>
/// The inputs of the UpdateMatchmakingConfiguration operation.
/// </summary>
public sealed record UpdateMatchmakingConfigurationRequest
{
    public required XAmzTargetUpdateMatchmakingConfiguration XAmzTarget { get; init; }
}
