using AmazonGamelift.Models.Enums;

namespace AmazonGamelift.Requests.AmazonGameliftApi;

/// <summary>
/// The inputs of the RequestUploadCredentials operation.
/// </summary>
public sealed record RequestUploadCredentialsRequest
{
    public required XAmzTargetRequestUploadCredentials XAmzTarget { get; init; }
}
