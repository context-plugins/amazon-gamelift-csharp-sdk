using AmazonGamelift.Models.Enums;

namespace AmazonGamelift.Requests.AmazonGameliftApi;

/// <summary>
/// The inputs of the CreateVpcPeeringAuthorization operation.
/// </summary>
public sealed record CreateVpcPeeringAuthorizationRequest
{
    public required XAmzTargetCreateVpcPeeringAuthorization XAmzTarget { get; init; }
}
