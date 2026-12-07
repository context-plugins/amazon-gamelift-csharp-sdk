using AmazonGamelift.Models.Enums;

namespace AmazonGamelift.Requests.AmazonGameliftApi;

/// <summary>
/// The inputs of the CreateLocation operation.
/// </summary>
public sealed record CreateLocationRequest
{
    public required XAmzTargetCreateLocation XAmzTarget { get; init; }
}
