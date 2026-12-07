using AmazonGamelift.Models.Enums;

namespace AmazonGamelift.Requests.AmazonGameliftApi;

/// <summary>
/// The inputs of the DescribeRuntimeConfiguration operation.
/// </summary>
public sealed record DescribeRuntimeConfigurationRequest
{
    public required XAmzTargetDescribeRuntimeConfiguration XAmzTarget { get; init; }
}
