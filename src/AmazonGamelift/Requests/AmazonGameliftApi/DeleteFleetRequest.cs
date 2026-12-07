using AmazonGamelift.Models.Enums;

namespace AmazonGamelift.Requests.AmazonGameliftApi;

/// <summary>
/// The inputs of the DeleteFleet operation.
/// </summary>
public sealed record DeleteFleetRequest
{
    public required XAmzTargetDeleteFleet XAmzTarget { get; init; }
}
