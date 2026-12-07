using AmazonGamelift.Models.Enums;

namespace AmazonGamelift.Requests.AmazonGameliftApi;

/// <summary>
/// The inputs of the DeregisterCompute operation.
/// </summary>
public sealed record DeregisterComputeRequest
{
    public required XAmzTargetDeregisterCompute XAmzTarget { get; init; }
}
