using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Models;

namespace AmazonGamelift.Models;

public record DeleteAliasInput
{
    /// <summary>
    /// A unique identifier of the alias that you want to delete. You can use either the alias ID or ARN value.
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
