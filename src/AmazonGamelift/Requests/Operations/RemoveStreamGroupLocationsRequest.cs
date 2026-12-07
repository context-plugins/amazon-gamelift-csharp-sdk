using System.Collections.Generic;

namespace AmazonGamelift.Requests.Operations;

/// <summary>
/// The inputs of the RemoveStreamGroupLocations operation.
/// </summary>
public sealed record RemoveStreamGroupLocationsRequest
{
    /// <summary>
    /// A stream group to remove the specified locations from. This value is an Amazon Resource Name (ARN) or ID that uniquely identifies the stream group resource. Example ARN: arn:aws:gameliftstreams:us-west-2:111122223333:streamgroup/sg-1AB2C3De4. Example ID: sg-1AB2C3De4.
    /// </summary>
    public required string Identifier { get; init; }

    /// <summary>
    /// A set of locations to remove this stream group. For example, us-east-1. For a complete list of locations that Amazon GameLift Streams supports, refer to Regions, quotas, and limitations in the Amazon GameLift Streams Developer Guide.
    /// </summary>
    public required IReadOnlyList<string> Locations { get; init; }
}
