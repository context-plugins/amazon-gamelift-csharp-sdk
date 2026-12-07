using AmazonGamelift.Models.Enums;

namespace AmazonGamelift.Requests.AmazonGameliftApi;

/// <summary>
/// The inputs of the UpdateScript operation.
/// </summary>
public sealed record UpdateScriptRequest
{
    public required XAmzTargetUpdateScript XAmzTarget { get; init; }
}
