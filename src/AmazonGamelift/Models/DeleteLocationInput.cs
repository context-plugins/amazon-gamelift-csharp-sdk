using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Models;

namespace AmazonGamelift.Models;

public record DeleteLocationInput
{
    /// <summary>
    /// The location name of the custom location to be deleted.
    /// </summary>
    [JsonPropertyName("LocationName")]
    public required string LocationName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
