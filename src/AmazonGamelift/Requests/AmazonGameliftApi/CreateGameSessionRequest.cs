using AmazonGamelift.Models.Enums;

namespace AmazonGamelift.Requests.AmazonGameliftApi;

/// <summary>
/// The inputs of the CreateGameSession operation.
/// </summary>
public sealed record CreateGameSessionRequest
{
    public required XAmzTargetCreateGameSession XAmzTarget { get; init; }
}
