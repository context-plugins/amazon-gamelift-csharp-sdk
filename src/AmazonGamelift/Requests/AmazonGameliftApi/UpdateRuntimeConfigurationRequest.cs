using AmazonGamelift.Models.Enums;

namespace AmazonGamelift.Requests.AmazonGameliftApi;

/// <summary>
/// The inputs of the UpdateRuntimeConfiguration operation.
/// </summary>
public sealed record UpdateRuntimeConfigurationRequest
{
    public required XAmzTargetUpdateRuntimeConfiguration XAmzTarget { get; init; }
}
