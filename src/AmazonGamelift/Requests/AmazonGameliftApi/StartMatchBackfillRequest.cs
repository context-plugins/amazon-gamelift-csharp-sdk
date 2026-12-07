using AmazonGamelift.Models.Enums;

namespace AmazonGamelift.Requests.AmazonGameliftApi;

/// <summary>
/// The inputs of the StartMatchBackfill operation.
/// </summary>
public sealed record StartMatchBackfillRequest
{
    public required XAmzTargetStartMatchBackfill XAmzTarget { get; init; }
}
