using AmazonGamelift.Models.Enums;

namespace AmazonGamelift.Requests.Operations;

/// <summary>
/// The inputs of the ClaimGameServer2 operation.
/// </summary>
public sealed record ClaimGameServer2Request
{
    public required XAmzTargetClaimGameServer XAmzTarget { get; init; }
}
