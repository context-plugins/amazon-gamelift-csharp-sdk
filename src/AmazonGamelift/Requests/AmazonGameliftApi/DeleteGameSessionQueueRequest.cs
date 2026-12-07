using AmazonGamelift.Models.Enums;

namespace AmazonGamelift.Requests.AmazonGameliftApi;

/// <summary>
/// The inputs of the DeleteGameSessionQueue operation.
/// </summary>
public sealed record DeleteGameSessionQueueRequest
{
    public required XAmzTargetDeleteGameSessionQueue XAmzTarget { get; init; }
}
