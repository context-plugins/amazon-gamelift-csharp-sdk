using AmazonGamelift.Models.Enums;

namespace AmazonGamelift.Requests.AmazonGameliftApi;

/// <summary>
/// The inputs of the UpdateGameSession operation.
/// </summary>
public sealed record UpdateGameSessionRequest
{
    public required XAmzTargetUpdateGameSession XAmzTarget { get; init; }
}
