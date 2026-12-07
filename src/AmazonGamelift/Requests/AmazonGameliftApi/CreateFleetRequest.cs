using AmazonGamelift.Models.Enums;

namespace AmazonGamelift.Requests.AmazonGameliftApi;

/// <summary>
/// The inputs of the CreateFleet operation.
/// </summary>
public sealed record CreateFleetRequest
{
    public required XAmzTargetCreateFleet XAmzTarget { get; init; }
}
