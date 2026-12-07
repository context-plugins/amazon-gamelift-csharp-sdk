using AmazonGamelift.Models;

namespace AmazonGamelift.Requests.Streamsessions;

/// <summary>
/// The inputs of the StartStreamSession operation.
/// </summary>
public sealed record StartStreamSessionRequest
{
    /// <summary>
    /// The stream group to run this stream session with. This value is an Amazon Resource Name (ARN) or ID that uniquely identifies the stream group resource. Example ARN: arn:aws:gameliftstreams:us-west-2:111122223333:streamgroup/sg-1AB2C3De4. Example ID: sg-1AB2C3De4.
    /// </summary>
    public required string Identifier { get; init; }

    public StreamgroupsStreamsessionsRequest? Body { get; init; }
}
