using AmazonGamelift.Models.Enums;

namespace AmazonGamelift.Requests.AmazonGameliftApi;

/// <summary>
/// The inputs of the CreatePlayerSessions operation.
/// </summary>
public sealed record CreatePlayerSessionsRequest
{
    public required XAmzTargetCreatePlayerSessions XAmzTarget { get; init; }
}
