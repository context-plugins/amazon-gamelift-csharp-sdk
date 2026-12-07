namespace AmazonGamelift.Requests.Operations;

/// <summary>
/// The inputs of the CreateStreamSessionAdminShell operation.
/// </summary>
public sealed record CreateStreamSessionAdminShellRequest
{
    /// <summary>
    /// The stream group that runs this stream session. This value is an Amazon Resource Name (ARN) or ID that uniquely identifies the stream group resource. Example ARN: arn:aws:gameliftstreams:us-west-2:111122223333:streamgroup/sg-1AB2C3De4. Example ID: sg-1AB2C3De4.
    /// </summary>
    public required string Identifier { get; init; }

    /// <summary>
    /// An Amazon Resource Name (ARN) or ID that uniquely identifies the stream session resource. Example ARN: arn:aws:gameliftstreams:us-west-2:111122223333:streamsession/sg-1AB2C3De4/ABC123def4567. Example ID: ABC123def4567.
    /// </summary>
    public required string StreamSessionIdentifier { get; init; }
}
