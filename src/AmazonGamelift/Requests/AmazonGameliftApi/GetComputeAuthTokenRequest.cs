using AmazonGamelift.Models.Enums;

namespace AmazonGamelift.Requests.AmazonGameliftApi;

/// <summary>
/// The inputs of the GetComputeAuthToken operation.
/// </summary>
public sealed record GetComputeAuthTokenRequest
{
    public required XAmzTargetGetComputeAuthToken XAmzTarget { get; init; }
}
