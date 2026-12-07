using AmazonGamelift.Models.Enums;

namespace AmazonGamelift.Requests.AmazonGameliftApi;

/// <summary>
/// The inputs of the DeleteVpcPeeringConnection operation.
/// </summary>
public sealed record DeleteVpcPeeringConnectionRequest
{
    public required XAmzTargetDeleteVpcPeeringConnection XAmzTarget { get; init; }
}
