using AmazonGamelift.Models.Enums;

namespace AmazonGamelift.Requests.AmazonGameliftApi;

/// <summary>
/// The inputs of the CreateVpcPeeringConnection operation.
/// </summary>
public sealed record CreateVpcPeeringConnectionRequest
{
    public required XAmzTargetCreateVpcPeeringConnection XAmzTarget { get; init; }
}
