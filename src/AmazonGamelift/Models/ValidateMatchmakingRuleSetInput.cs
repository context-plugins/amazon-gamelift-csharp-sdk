using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Models;

namespace AmazonGamelift.Models;

public record ValidateMatchmakingRuleSetInput
{
    /// <summary>
    /// A collection of matchmaking rules to validate, formatted as a JSON string.
    /// </summary>
    [JsonPropertyName("RuleSetBody")]
    public required string RuleSetBody
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
