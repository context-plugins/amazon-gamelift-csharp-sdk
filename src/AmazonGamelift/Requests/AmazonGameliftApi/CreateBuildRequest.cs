using AmazonGamelift.Models.Enums;

namespace AmazonGamelift.Requests.AmazonGameliftApi;

/// <summary>
/// The inputs of the CreateBuild operation.
/// </summary>
public sealed record CreateBuildRequest
{
    public required XAmzTargetCreateBuild XAmzTarget { get; init; }
}
