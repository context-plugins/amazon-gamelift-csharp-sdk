using AmazonGamelift.Models.Enums;

namespace AmazonGamelift.Requests.AmazonGameliftApi;

/// <summary>
/// The inputs of the UpdateFleetPortSettings operation.
/// </summary>
public sealed record UpdateFleetPortSettingsRequest
{
    public required XAmzTargetUpdateFleetPortSettings XAmzTarget { get; init; }
}
