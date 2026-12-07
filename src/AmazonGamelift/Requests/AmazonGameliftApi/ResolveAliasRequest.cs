using AmazonGamelift.Models.Enums;

namespace AmazonGamelift.Requests.AmazonGameliftApi;

/// <summary>
/// The inputs of the ResolveAlias operation.
/// </summary>
public sealed record ResolveAliasRequest
{
    public required XAmzTargetResolveAlias XAmzTarget { get; init; }
}
