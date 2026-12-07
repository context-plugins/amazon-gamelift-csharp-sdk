using AmazonGamelift.Models;

namespace AmazonGamelift.Requests.Streamgroups;

/// <summary>
/// The inputs of the CreateStreamGroup operation.
/// </summary>
public sealed record CreateStreamGroupRequest
{
    public StreamgroupsRequest? Body { get; init; }
}
