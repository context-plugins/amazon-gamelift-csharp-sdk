using AmazonGamelift.Models.Enums;

namespace AmazonGamelift.Requests.AmazonGameliftApi;

/// <summary>
/// The inputs of the GetComputeAccess operation.
/// </summary>
public sealed record GetComputeAccessRequest
{
    public required XAmzTargetGetComputeAccess XAmzTarget { get; init; }
}
