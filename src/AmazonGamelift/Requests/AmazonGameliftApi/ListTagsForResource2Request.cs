namespace AmazonGamelift.Requests.AmazonGameliftApi;

/// <summary>
/// The inputs of the ListTagsForResource2 operation.
/// </summary>
public sealed record ListTagsForResource2Request
{
    /// <summary>
    /// The Amazon Resource Name (ARN) that you want to retrieve tags for. To get an Amazon GameLift Streams resource ARN, call a List or Get operation for the resource.
    /// </summary>
    public required string ResourceArn { get; init; }
}
