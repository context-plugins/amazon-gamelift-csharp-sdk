using AmazonGamelift.Models.Enums;

namespace AmazonGamelift.Requests.Operations;

/// <summary>
/// The inputs of the TerminateGameSession operation.
/// </summary>
public sealed record TerminateGameSessionRequest
{
    public required XAmzTargetTerminateGameSession XAmzTarget { get; init; }
}
