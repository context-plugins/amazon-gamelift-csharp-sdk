using AmazonGamelift.Models.Enums;

namespace AmazonGamelift.Requests.AmazonGameliftApi;

/// <summary>
/// The inputs of the DeleteAlias operation.
/// </summary>
public sealed record DeleteAliasRequest
{
    public required XAmzTargetDeleteAlias XAmzTarget { get; init; }
}
