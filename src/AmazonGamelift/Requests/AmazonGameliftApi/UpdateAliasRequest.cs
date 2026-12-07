using AmazonGamelift.Models.Enums;

namespace AmazonGamelift.Requests.AmazonGameliftApi;

/// <summary>
/// The inputs of the UpdateAlias operation.
/// </summary>
public sealed record UpdateAliasRequest
{
    public required XAmzTargetUpdateAlias XAmzTarget { get; init; }
}
