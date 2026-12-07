using AmazonGamelift.Models;

namespace AmazonGamelift.Requests.Operations;

/// <summary>
/// The inputs of the RevokeStreamUrl operation.
/// </summary>
public sealed record RevokeStreamUrlRequest
{
    /// <summary>
    /// An Amazon Resource Name (ARN) or ID that uniquely identifies the stream group resource. Example ARN: arn:aws:gameliftstreams:us-west-2:111122223333:streamgroup/sg-1AB2C3De4. Example ID: sg-1AB2C3De4. This is the stream group that owns the stream URL.
    /// </summary>
    public required string Identifier { get; init; }

    /// <summary>
    /// The unique identifier of the stream URL to revoke. Specify a stream URL ID or Amazon Resource Name (ARN). Example ARN: arn:aws:gameliftstreams:us-west-2:111122223333:streamurl/sg-1AB2C3De4/su-1AB2C3De4. Example ID: su-1AB2C3De4.
    /// </summary>
    public required string StreamUrlIdentifier { get; init; }

    public StreamgroupsStreamurlsRevokeRequest? Body { get; init; }
}
