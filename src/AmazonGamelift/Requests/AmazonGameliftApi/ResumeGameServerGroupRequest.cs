using AmazonGamelift.Models.Enums;

namespace AmazonGamelift.Requests.AmazonGameliftApi;

/// <summary>
/// The inputs of the ResumeGameServerGroup operation.
/// </summary>
public sealed record ResumeGameServerGroupRequest
{
    public required XAmzTargetResumeGameServerGroup XAmzTarget { get; init; }
}
