using AmazonGamelift.Models.Enums;

namespace AmazonGamelift.Requests.AmazonGameliftApi;

/// <summary>
/// The inputs of the ClaimGameServer operation.
/// </summary>
public sealed record ClaimGameServerRequest
{
    public required XAmzTargetClaimGameServer XAmzTarget { get; init; }
}
