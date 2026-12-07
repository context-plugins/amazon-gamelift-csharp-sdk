using AmazonGamelift.Models.Enums;

namespace AmazonGamelift.Requests.AmazonGameliftApi;

/// <summary>
/// The inputs of the DeleteVpcPeeringAuthorization operation.
/// </summary>
public sealed record DeleteVpcPeeringAuthorizationRequest
{
    public required XAmzTargetDeleteVpcPeeringAuthorization XAmzTarget { get; init; }
}
