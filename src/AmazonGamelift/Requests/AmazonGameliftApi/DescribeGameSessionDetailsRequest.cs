using AmazonGamelift.Models.Enums;

namespace AmazonGamelift.Requests.AmazonGameliftApi;

/// <summary>
/// The inputs of the DescribeGameSessionDetails operation.
/// </summary>
public sealed record DescribeGameSessionDetailsRequest
{
    public required XAmzTargetDescribeGameSessionDetails XAmzTarget { get; init; }
}
