using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Models;

namespace AmazonGamelift.Models;

public record DescribeGameSessionPlacementInput
{
    /// <summary>
    /// A unique identifier for a game session placement to retrieve.
    /// </summary>
    [JsonPropertyName("PlacementId")]
    public required string PlacementId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
