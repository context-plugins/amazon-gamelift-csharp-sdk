using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Models;

namespace AmazonGamelift.Models;

public record StreamSessionAccessNotReadyExceptionError
{
    /// <summary>
    /// Description of the error.
    /// </summary>
    [JsonPropertyName("Message")]
    public required string Message
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
