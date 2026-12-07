using AmazonGamelift.Models.Enums;

namespace AmazonGamelift.Requests.AmazonGameliftApi;

/// <summary>
/// The inputs of the CreatePlayerSession operation.
/// </summary>
public sealed record CreatePlayerSessionRequest
{
    public required XAmzTargetCreatePlayerSession XAmzTarget { get; init; }
}
