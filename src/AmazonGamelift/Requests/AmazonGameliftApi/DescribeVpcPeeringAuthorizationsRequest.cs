using AmazonGamelift.Models.Enums;

namespace AmazonGamelift.Requests.AmazonGameliftApi;

/// <summary>
/// The inputs of the DescribeVpcPeeringAuthorizations operation.
/// </summary>
public sealed record DescribeVpcPeeringAuthorizationsRequest
{
    public required XAmzTargetDescribeVpcPeeringAuthorizations XAmzTarget { get; init; }
}
