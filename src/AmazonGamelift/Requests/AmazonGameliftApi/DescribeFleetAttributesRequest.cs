using AmazonGamelift.Models.Enums;

namespace AmazonGamelift.Requests.AmazonGameliftApi;

/// <summary>
/// The inputs of the DescribeFleetAttributes operation.
/// </summary>
public sealed record DescribeFleetAttributesRequest
{
    public required XAmzTargetDescribeFleetAttributes XAmzTarget { get; init; }
}
