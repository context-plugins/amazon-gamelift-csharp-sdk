using AmazonGamelift.Models.Enums;

namespace AmazonGamelift.Requests.AmazonGameliftApi;

/// <summary>
/// The inputs of the ListCompute operation.
/// </summary>
public sealed record ListComputeRequest
{
    public required XAmzTargetListCompute XAmzTarget { get; init; }
}
