using System.Text.Json.Serialization;
using AmazonGamelift.Core.Models;

namespace AmazonGamelift.Models;

public record Ec2InstanceCounts
{
    /// <summary>
    /// Requested number of active instances. Amazon GameLift Servers takes action as needed to maintain the desired number of instances. Capacity is scaled up or down by changing the desired instances. A change in the desired instances value can take up to 1 minute to be reflected when viewing a fleet's capacity settings.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DESIRED")]
    public int? Desired { get; init; }

    /// <summary>
    /// The minimum instance count value allowed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MINIMUM")]
    public int? Minimum { get; init; }

    /// <summary>
    /// The maximum instance count value allowed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MAXIMUM")]
    public int? Maximum { get; init; }

    /// <summary>
    /// Number of instances that are starting but not yet active.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PENDING")]
    public int? Pending { get; init; }

    /// <summary>
    /// Actual number of instances that are ready to host game sessions.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ACTIVE")]
    public int? Active { get; init; }

    /// <summary>
    /// Number of active instances that are not currently hosting a game session.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IDLE")]
    public int? Idle { get; init; }

    /// <summary>
    /// Number of instances that are no longer active but haven't yet been terminated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TERMINATING")]
    public int? Terminating { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
