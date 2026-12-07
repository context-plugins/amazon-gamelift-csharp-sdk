using AmazonGamelift.Models.Enums;

namespace AmazonGamelift.Requests.AmazonGameliftApi;

/// <summary>
/// The inputs of the ListBuilds operation.
/// </summary>
public sealed record ListBuildsRequest
{
    public required XAmzTargetListBuilds XAmzTarget { get; init; }
}
