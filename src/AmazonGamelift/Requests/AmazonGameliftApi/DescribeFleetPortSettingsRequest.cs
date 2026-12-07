using AmazonGamelift.Models.Enums;

namespace AmazonGamelift.Requests.AmazonGameliftApi;

/// <summary>
/// The inputs of the DescribeFleetPortSettings operation.
/// </summary>
public sealed record DescribeFleetPortSettingsRequest
{
    public required XAmzTargetDescribeFleetPortSettings XAmzTarget { get; init; }
}
