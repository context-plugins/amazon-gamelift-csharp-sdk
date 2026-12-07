using AmazonGamelift.Models.Enums;

namespace AmazonGamelift.Requests.Operations;

/// <summary>
/// The inputs of the GetPlayerConnectionDetails operation.
/// </summary>
public sealed record GetPlayerConnectionDetailsRequest
{
    public required XAmzTargetGetPlayerConnectionDetails XAmzTarget { get; init; }
}
