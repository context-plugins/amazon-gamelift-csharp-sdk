using AmazonGamelift.Models.Enums;

namespace AmazonGamelift.Requests.AmazonGameliftApi;

/// <summary>
/// The inputs of the DeleteMatchmakingConfiguration operation.
/// </summary>
public sealed record DeleteMatchmakingConfigurationRequest
{
    public required XAmzTargetDeleteMatchmakingConfiguration XAmzTarget { get; init; }
}
