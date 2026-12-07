using AmazonGamelift.Models.Enums;

namespace AmazonGamelift.Requests.AmazonGameliftApi;

/// <summary>
/// The inputs of the DeleteScalingPolicy operation.
/// </summary>
public sealed record DeleteScalingPolicyRequest
{
    public required XAmzTargetDeleteScalingPolicy XAmzTarget { get; init; }
}
