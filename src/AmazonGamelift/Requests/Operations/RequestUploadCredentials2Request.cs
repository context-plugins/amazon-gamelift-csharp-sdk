using AmazonGamelift.Models.Enums;

namespace AmazonGamelift.Requests.Operations;

/// <summary>
/// The inputs of the RequestUploadCredentials2 operation.
/// </summary>
public sealed record RequestUploadCredentials2Request
{
    public required XAmzTargetRequestUploadCredentials XAmzTarget { get; init; }
}
