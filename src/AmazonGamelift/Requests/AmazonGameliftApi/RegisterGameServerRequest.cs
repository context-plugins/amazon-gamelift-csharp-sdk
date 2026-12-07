using AmazonGamelift.Models.Enums;

namespace AmazonGamelift.Requests.AmazonGameliftApi;

/// <summary>
/// The inputs of the RegisterGameServer operation.
/// </summary>
public sealed record RegisterGameServerRequest
{
    public required XAmzTargetRegisterGameServer XAmzTarget { get; init; }
}
