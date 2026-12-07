using AmazonGamelift.Models;

namespace AmazonGamelift.Requests.AmazonGameliftApi;

/// <summary>
/// The inputs of the TagResource2 operation.
/// </summary>
public sealed record TagResource2Request
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the Amazon GameLift Streams resource that you want to apply tags to.
    /// </summary>
    public required string ResourceArn { get; init; }

    public TagsRequest? Body { get; init; }
}
