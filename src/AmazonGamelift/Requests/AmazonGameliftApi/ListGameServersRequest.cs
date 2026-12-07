using AmazonGamelift.Models.Enums;

namespace AmazonGamelift.Requests.AmazonGameliftApi;

/// <summary>
/// The inputs of the ListGameServers operation.
/// </summary>
public sealed record ListGameServersRequest
{
    public required XAmzTargetListGameServers XAmzTarget { get; init; }
}
