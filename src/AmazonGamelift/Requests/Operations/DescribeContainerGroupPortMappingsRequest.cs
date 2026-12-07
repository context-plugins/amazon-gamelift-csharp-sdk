using AmazonGamelift.Models.Enums;

namespace AmazonGamelift.Requests.Operations;

/// <summary>
/// The inputs of the DescribeContainerGroupPortMappings operation.
/// </summary>
public sealed record DescribeContainerGroupPortMappingsRequest
{
    public required XAmzTargetDescribeContainerGroupPortMappings XAmzTarget { get; init; }
}
