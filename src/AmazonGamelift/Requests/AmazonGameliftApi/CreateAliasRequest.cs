using AmazonGamelift.Models.Enums;

namespace AmazonGamelift.Requests.AmazonGameliftApi;

/// <summary>
/// The inputs of the CreateAlias operation.
/// </summary>
public sealed record CreateAliasRequest
{
    public required XAmzTargetCreateAlias XAmzTarget { get; init; }
}
