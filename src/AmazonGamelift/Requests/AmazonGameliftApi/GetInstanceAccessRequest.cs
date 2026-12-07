using AmazonGamelift.Models.Enums;

namespace AmazonGamelift.Requests.AmazonGameliftApi;

/// <summary>
/// The inputs of the GetInstanceAccess operation.
/// </summary>
public sealed record GetInstanceAccessRequest
{
    public required XAmzTargetGetInstanceAccess XAmzTarget { get; init; }
}
