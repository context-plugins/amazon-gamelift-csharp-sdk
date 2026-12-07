using AmazonGamelift.Models.Enums;

namespace AmazonGamelift.Requests.AmazonGameliftApi;

/// <summary>
/// The inputs of the CreateScript operation.
/// </summary>
public sealed record CreateScriptRequest
{
    public required XAmzTargetCreateScript XAmzTarget { get; init; }
}
