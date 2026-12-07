using AmazonGamelift.Models;

namespace AmazonGamelift.Requests.Operations;

/// <summary>
/// The inputs of the AddStreamGroupLocations operation.
/// </summary>
public sealed record AddStreamGroupLocationsRequest
{
    /// <summary>
    /// A stream group to add the specified locations to. This value is an Amazon Resource Name (ARN) or ID that uniquely identifies the stream group resource. Example ARN: arn:aws:gameliftstreams:us-west-2:111122223333:streamgroup/sg-1AB2C3De4. Example ID: sg-1AB2C3De4.
    /// </summary>
    public required string Identifier { get; init; }

    public StreamgroupsLocationsRequest? Body { get; init; }
}
