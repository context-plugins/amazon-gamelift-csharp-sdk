using AmazonGamelift.Models;

namespace AmazonGamelift.Requests.Streamgroups;

/// <summary>
/// The inputs of the UpdateStreamGroup operation.
/// </summary>
public sealed record UpdateStreamGroupRequest
{
    /// <summary>
    /// An Amazon Resource Name (ARN) or ID that uniquely identifies the stream group resource. Example ARN: arn:aws:gameliftstreams:us-west-2:111122223333:streamgroup/sg-1AB2C3De4. Example ID: sg-1AB2C3De4.
    /// </summary>
    public required string Identifier { get; init; }

    public StreamgroupsRequestUpdateStreamGroup? Body { get; init; }
}
