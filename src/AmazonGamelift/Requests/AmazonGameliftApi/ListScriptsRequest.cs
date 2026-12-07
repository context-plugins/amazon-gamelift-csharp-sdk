using AmazonGamelift.Models.Enums;

namespace AmazonGamelift.Requests.AmazonGameliftApi;

/// <summary>
/// The inputs of the ListScripts operation.
/// </summary>
public sealed record ListScriptsRequest
{
    public required XAmzTargetListScripts XAmzTarget { get; init; }
}
