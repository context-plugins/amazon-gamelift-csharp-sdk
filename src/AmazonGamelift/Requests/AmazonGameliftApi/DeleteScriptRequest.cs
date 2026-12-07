using AmazonGamelift.Models.Enums;

namespace AmazonGamelift.Requests.AmazonGameliftApi;

/// <summary>
/// The inputs of the DeleteScript operation.
/// </summary>
public sealed record DeleteScriptRequest
{
    public required XAmzTargetDeleteScript XAmzTarget { get; init; }
}
