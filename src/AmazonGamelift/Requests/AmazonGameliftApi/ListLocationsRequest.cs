using AmazonGamelift.Models.Enums;

namespace AmazonGamelift.Requests.AmazonGameliftApi;

/// <summary>
/// The inputs of the ListLocations operation.
/// </summary>
public sealed record ListLocationsRequest
{
    public required XAmzTargetListLocations XAmzTarget { get; init; }
}
