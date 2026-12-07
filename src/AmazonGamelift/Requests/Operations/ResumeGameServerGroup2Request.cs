using AmazonGamelift.Models.Enums;

namespace AmazonGamelift.Requests.Operations;

/// <summary>
/// The inputs of the ResumeGameServerGroup2 operation.
/// </summary>
public sealed record ResumeGameServerGroup2Request
{
    public required XAmzTargetResumeGameServerGroup XAmzTarget { get; init; }
}
