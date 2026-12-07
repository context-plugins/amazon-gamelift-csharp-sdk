using AmazonGamelift.Models;

namespace AmazonGamelift.Requests.Applications;

/// <summary>
/// The inputs of the CreateApplication operation.
/// </summary>
public sealed record CreateApplicationRequest
{
    public ApplicationsRequest? Body { get; init; }
}
