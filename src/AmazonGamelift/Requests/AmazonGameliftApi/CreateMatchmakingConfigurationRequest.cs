using AmazonGamelift.Models.Enums;

namespace AmazonGamelift.Requests.AmazonGameliftApi;

/// <summary>
/// The inputs of the CreateMatchmakingConfiguration operation.
/// </summary>
public sealed record CreateMatchmakingConfigurationRequest
{
    public required XAmzTargetCreateMatchmakingConfiguration XAmzTarget { get; init; }
}
