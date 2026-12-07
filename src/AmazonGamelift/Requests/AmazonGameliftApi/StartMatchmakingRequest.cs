using AmazonGamelift.Models.Enums;

namespace AmazonGamelift.Requests.AmazonGameliftApi;

/// <summary>
/// The inputs of the StartMatchmaking operation.
/// </summary>
public sealed record StartMatchmakingRequest
{
    public required XAmzTargetStartMatchmaking XAmzTarget { get; init; }
}
