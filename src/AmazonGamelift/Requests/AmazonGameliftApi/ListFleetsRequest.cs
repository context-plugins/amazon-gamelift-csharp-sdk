using AmazonGamelift.Models.Enums;

namespace AmazonGamelift.Requests.AmazonGameliftApi;

/// <summary>
/// The inputs of the ListFleets operation.
/// </summary>
public sealed record ListFleetsRequest
{
    public required XAmzTargetListFleets XAmzTarget { get; init; }
}
