using AmazonGamelift.Models.Enums;

namespace AmazonGamelift.Requests.AmazonGameliftApi;

/// <summary>
/// The inputs of the CreateGameSessionQueue operation.
/// </summary>
public sealed record CreateGameSessionQueueRequest
{
    public required XAmzTargetCreateGameSessionQueue XAmzTarget { get; init; }
}
