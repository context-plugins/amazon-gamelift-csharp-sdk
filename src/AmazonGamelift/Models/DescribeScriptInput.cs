using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Models;

namespace AmazonGamelift.Models;

public record DescribeScriptInput
{
    /// <summary>
    /// A unique identifier for the Realtime script to retrieve properties for. You can use either the script ID or ARN value.
    /// </summary>
    [JsonPropertyName("ScriptId")]
    public required string ScriptId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
