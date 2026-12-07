using AmazonGamelift.Models.Enums;

namespace AmazonGamelift.Requests.AmazonGameliftApi;

/// <summary>
/// The inputs of the DescribeFleetLocationAttributes operation.
/// </summary>
public sealed record DescribeFleetLocationAttributesRequest
{
    public required XAmzTargetDescribeFleetLocationAttributes XAmzTarget { get; init; }
}
