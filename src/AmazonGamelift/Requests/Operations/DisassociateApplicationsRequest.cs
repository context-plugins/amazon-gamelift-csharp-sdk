using AmazonGamelift.Models;

namespace AmazonGamelift.Requests.Operations;

/// <summary>
/// The inputs of the DisassociateApplications operation.
/// </summary>
public sealed record DisassociateApplicationsRequest
{
    /// <summary>
    /// A stream group to disassociate these applications from. This value is an Amazon Resource Name (ARN) or ID that uniquely identifies the stream group resource. Example ARN: arn:aws:gameliftstreams:us-west-2:111122223333:streamgroup/sg-1AB2C3De4. Example ID: sg-1AB2C3De4.
    /// </summary>
    public required string Identifier { get; init; }

    public StreamgroupsDisassociationsRequest? Body { get; init; }
}
