using AmazonGamelift.Models.Enums;

namespace AmazonGamelift.Requests.Operations;

/// <summary>
/// The inputs of the ResolveAlias2 operation.
/// </summary>
public sealed record ResolveAlias2Request
{
    public required XAmzTargetResolveAlias XAmzTarget { get; init; }
}
