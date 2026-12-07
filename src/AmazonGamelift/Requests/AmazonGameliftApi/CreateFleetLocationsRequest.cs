using AmazonGamelift.Models.Enums;

namespace AmazonGamelift.Requests.AmazonGameliftApi;

/// <summary>
/// The inputs of the CreateFleetLocations operation.
/// </summary>
public sealed record CreateFleetLocationsRequest
{
    public required XAmzTargetCreateFleetLocations XAmzTarget { get; init; }
}
