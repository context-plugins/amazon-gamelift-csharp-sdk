using AmazonGamelift.Models.Enums;

namespace AmazonGamelift.Requests.AmazonGameliftApi;

/// <summary>
/// The inputs of the PutScalingPolicy operation.
/// </summary>
public sealed record PutScalingPolicyRequest
{
    public required XAmzTargetPutScalingPolicy XAmzTarget { get; init; }
}
