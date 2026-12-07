namespace AmazonGamelift.Requests.Operations;

/// <summary>
/// The inputs of the ListApplicationShaderCaches operation.
/// </summary>
public sealed record ListApplicationShaderCachesRequest
{
    /// <summary>
    /// An Amazon Resource Name (ARN) or ID that uniquely identifies the application resource. Example ARN: arn:aws:gameliftstreams:us-west-2:111122223333:application/a-9ZY8X7Wv6. Example ID: a-9ZY8X7Wv6.
    /// </summary>
    public required string Identifier { get; init; }
}
