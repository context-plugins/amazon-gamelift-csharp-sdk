using AmazonGamelift.Models.Enums;

namespace AmazonGamelift.Requests.AmazonGameliftApi;

/// <summary>
/// The inputs of the DeregisterGameServer operation.
/// </summary>
public sealed record DeregisterGameServerRequest
{
    public required XAmzTargetDeregisterGameServer XAmzTarget { get; init; }
}
