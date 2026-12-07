using AmazonGamelift.Models.Enums;

namespace AmazonGamelift.Requests.AmazonGameliftApi;

/// <summary>
/// The inputs of the DescribeFleetEvents operation.
/// </summary>
public sealed record DescribeFleetEventsRequest
{
    public required XAmzTargetDescribeFleetEvents XAmzTarget { get; init; }
}
