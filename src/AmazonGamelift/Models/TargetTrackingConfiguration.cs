using System.Text.Json.Serialization;
using AmazonGamelift.Core.Models;

namespace AmazonGamelift.Models;

public record TargetTrackingConfiguration
{
    /// <summary>
    /// Desired value to use with a game server group target-based scaling policy.
    /// </summary>
    [JsonPropertyName("TargetValue")]
    public required double TargetValue { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
