using AmazonGamelift.Models.Enums;

namespace AmazonGamelift.Requests.AmazonGameliftApi;

/// <summary>
/// The inputs of the ListAliases operation.
/// </summary>
public sealed record ListAliasesRequest
{
    public required XAmzTargetListAliases XAmzTarget { get; init; }
}
