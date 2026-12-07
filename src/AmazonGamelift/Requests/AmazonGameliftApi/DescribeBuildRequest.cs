using AmazonGamelift.Models.Enums;

namespace AmazonGamelift.Requests.AmazonGameliftApi;

/// <summary>
/// The inputs of the DescribeBuild operation.
/// </summary>
public sealed record DescribeBuildRequest
{
    public required XAmzTargetDescribeBuild XAmzTarget { get; init; }
}
