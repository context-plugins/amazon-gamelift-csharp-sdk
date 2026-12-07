using AmazonGamelift.Models.Enums;

namespace AmazonGamelift.Requests.AmazonGameliftApi;

/// <summary>
/// The inputs of the DescribeVpcPeeringConnections operation.
/// </summary>
public sealed record DescribeVpcPeeringConnectionsRequest
{
    public required XAmzTargetDescribeVpcPeeringConnections XAmzTarget { get; init; }
}
