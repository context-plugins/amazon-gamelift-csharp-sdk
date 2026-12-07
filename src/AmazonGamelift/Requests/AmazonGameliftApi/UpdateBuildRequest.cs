using AmazonGamelift.Models.Enums;

namespace AmazonGamelift.Requests.AmazonGameliftApi;

/// <summary>
/// The inputs of the UpdateBuild operation.
/// </summary>
public sealed record UpdateBuildRequest
{
    public required XAmzTargetUpdateBuild XAmzTarget { get; init; }
}
