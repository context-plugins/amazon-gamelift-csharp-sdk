using AmazonGamelift.Models.Enums;

namespace AmazonGamelift.Requests.AmazonGameliftApi;

/// <summary>
/// The inputs of the UpdateFleetAttributes operation.
/// </summary>
public sealed record UpdateFleetAttributesRequest
{
    public required XAmzTargetUpdateFleetAttributes XAmzTarget { get; init; }
}
