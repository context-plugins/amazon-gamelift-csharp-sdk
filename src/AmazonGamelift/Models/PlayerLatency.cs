using System.Text.Json.Serialization;
using AmazonGamelift.Core.Models;

namespace AmazonGamelift.Models;

public record PlayerLatency
{
    /// <summary>
    /// A unique identifier for a player associated with the latency data.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PlayerId")]
    public string? PlayerId { get; init; }

    /// <summary>
    /// Name of the Region or custom location that is associated with the latency value. For Amazon GameLift Servers Anywhere fleets, use the custom location name.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RegionIdentifier")]
    public string? RegionIdentifier { get; init; }

    /// <summary>
    /// Amount of time that represents the time lag experienced by the player when connected to the specified Region.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LatencyInMilliseconds")]
    public double? LatencyInMilliseconds { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
