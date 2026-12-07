using System.Collections.Generic;

namespace AmazonGamelift.Requests.AmazonGameliftApi;

/// <summary>
/// The inputs of the UntagResource2 operation.
/// </summary>
public sealed record UntagResource2Request
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the Amazon GameLift Streams resource that you want to remove tags from.
    /// </summary>
    public required string ResourceArn { get; init; }

    /// <summary>
    /// A list of tag keys to remove from the specified Amazon GameLift Streams resource.
    /// </summary>
    public required IReadOnlyList<string> TagKeys { get; init; }
}
