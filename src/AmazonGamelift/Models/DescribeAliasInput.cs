using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Models;

namespace AmazonGamelift.Models;

public record DescribeAliasInput
{
    /// <summary>
    /// The unique identifier for the fleet alias that you want to retrieve. You can use either the alias ID or ARN value.
    /// </summary>
    [JsonPropertyName("AliasId")]
    public required string AliasId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
