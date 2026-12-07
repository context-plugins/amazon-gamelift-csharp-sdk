using AmazonGamelift.Models.Enums;

namespace AmazonGamelift.Requests.AmazonGameliftApi;

/// <summary>
/// The inputs of the ListGameServerGroups operation.
/// </summary>
public sealed record ListGameServerGroupsRequest
{
    public required XAmzTargetListGameServerGroups XAmzTarget { get; init; }
}
