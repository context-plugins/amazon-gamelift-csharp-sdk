using AmazonGamelift.Models.Enums;

namespace AmazonGamelift.Requests.AmazonGameliftApi;

/// <summary>
/// The inputs of the DescribeScript operation.
/// </summary>
public sealed record DescribeScriptRequest
{
    public required XAmzTargetDescribeScript XAmzTarget { get; init; }
}
