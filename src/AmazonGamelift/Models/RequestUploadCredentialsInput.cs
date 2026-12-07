using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Models;

namespace AmazonGamelift.Models;

public record RequestUploadCredentialsInput
{
    /// <summary>
    /// A unique identifier for the build to get credentials for. You can use either the build ID or ARN value.
    /// </summary>
    [JsonPropertyName("BuildId")]
    public required string BuildId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
