using AmazonGamelift.Models.Enums;

namespace AmazonGamelift.Requests.AmazonGameliftApi;

/// <summary>
/// The inputs of the DescribeMatchmakingConfigurations operation.
/// </summary>
public sealed record DescribeMatchmakingConfigurationsRequest
{
    public required XAmzTargetDescribeMatchmakingConfigurations XAmzTarget { get; init; }
}
