using AmazonGamelift.Models.Enums;

namespace AmazonGamelift.Requests.AmazonGameliftApi;

/// <summary>
/// The inputs of the SearchGameSessions operation.
/// </summary>
public sealed record SearchGameSessionsRequest
{
    public required XAmzTargetSearchGameSessions XAmzTarget { get; init; }
}
