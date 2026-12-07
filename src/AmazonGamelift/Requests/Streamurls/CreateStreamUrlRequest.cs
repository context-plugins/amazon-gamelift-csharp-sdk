using AmazonGamelift.Models;

namespace AmazonGamelift.Requests.Streamurls;

/// <summary>
/// The inputs of the CreateStreamUrl operation.
/// </summary>
public sealed record CreateStreamUrlRequest
{
    /// <summary>
    /// An Amazon Resource Name (ARN) or ID that uniquely identifies the stream group resource. Example ARN: arn:aws:gameliftstreams:us-west-2:111122223333:streamgroup/sg-1AB2C3De4. Example ID: sg-1AB2C3De4. The stream session runs in this stream group.
    /// </summary>
    public required string Identifier { get; init; }

    public StreamgroupsStreamurlsRequest? Body { get; init; }
}
