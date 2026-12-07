using AmazonGamelift.Models.Enums;

namespace AmazonGamelift.Requests.AmazonGameliftApi;

/// <summary>
/// The inputs of the DeleteFleetLocations operation.
/// </summary>
public sealed record DeleteFleetLocationsRequest
{
    public required XAmzTargetDeleteFleetLocations XAmzTarget { get; init; }
}
