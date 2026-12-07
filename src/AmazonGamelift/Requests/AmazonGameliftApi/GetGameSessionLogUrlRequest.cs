using AmazonGamelift.Models.Enums;

namespace AmazonGamelift.Requests.AmazonGameliftApi;

/// <summary>
/// The inputs of the GetGameSessionLogUrl operation.
/// </summary>
public sealed record GetGameSessionLogUrlRequest
{
    public required XAmzTargetGetGameSessionLogUrl XAmzTarget { get; init; }
}
