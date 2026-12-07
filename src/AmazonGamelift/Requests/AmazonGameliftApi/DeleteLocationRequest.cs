using AmazonGamelift.Models.Enums;

namespace AmazonGamelift.Requests.AmazonGameliftApi;

/// <summary>
/// The inputs of the DeleteLocation operation.
/// </summary>
public sealed record DeleteLocationRequest
{
    public required XAmzTargetDeleteLocation XAmzTarget { get; init; }
}
