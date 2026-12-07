using AmazonGamelift.Models.Enums;

namespace AmazonGamelift.Requests.AmazonGameliftApi;

/// <summary>
/// The inputs of the DescribeAlias operation.
/// </summary>
public sealed record DescribeAliasRequest
{
    public required XAmzTargetDescribeAlias XAmzTarget { get; init; }
}
