using AmazonGamelift.Models.Enums;

namespace AmazonGamelift.Requests.AmazonGameliftApi;

/// <summary>
/// The inputs of the DeleteBuild operation.
/// </summary>
public sealed record DeleteBuildRequest
{
    public required XAmzTargetDeleteBuild XAmzTarget { get; init; }
}
