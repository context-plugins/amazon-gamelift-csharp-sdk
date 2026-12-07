using AmazonGamelift.Models.Enums;

namespace AmazonGamelift.Requests.AmazonGameliftApi;

/// <summary>
/// The inputs of the AcceptMatch operation.
/// </summary>
public sealed record AcceptMatchRequest
{
    public required XAmzTarget XAmzTarget { get; init; }
}
