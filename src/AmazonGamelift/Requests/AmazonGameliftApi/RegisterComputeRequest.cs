using AmazonGamelift.Models.Enums;

namespace AmazonGamelift.Requests.AmazonGameliftApi;

/// <summary>
/// The inputs of the RegisterCompute operation.
/// </summary>
public sealed record RegisterComputeRequest
{
    public required XAmzTargetRegisterCompute XAmzTarget { get; init; }
}
