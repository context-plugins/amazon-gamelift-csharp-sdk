using AmazonGamelift.Models;

namespace AmazonGamelift.Requests.Operations;

/// <summary>
/// The inputs of the CreateStreamSessionConnection operation.
/// </summary>
public sealed record CreateStreamSessionConnectionRequest
{
    /// <summary>
    /// Amazon Resource Name (ARN) or ID that uniquely identifies the stream group resource. Example ARN: arn:aws:gameliftstreams:us-west-2:111122223333:streamgroup/sg-1AB2C3De4. Example ID: sg-1AB2C3De4. The stream group that you want to run this stream session with. The stream group must be in ACTIVE status.
    /// </summary>
    public required string Identifier { get; init; }

    /// <summary>
    /// Amazon Resource Name (ARN) or ID that uniquely identifies the stream session resource. Example ARN: arn:aws:gameliftstreams:us-west-2:111122223333:streamsession/sg-1AB2C3De4/ABC123def4567. Example ID: ABC123def4567. The stream session must be in PENDING_CLIENT_RECONNECTION or ACTIVE status.
    /// </summary>
    public required string StreamSessionIdentifier { get; init; }

    public StreamgroupsStreamsessionsConnectionsRequest? Body { get; init; }
}
