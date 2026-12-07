using System.Text.Json.Serialization;
using AmazonGamelift.Core.Models;

namespace AmazonGamelift.Models;

public record PlayerLatencyPolicy
{
    /// <summary>
    /// The maximum latency value that is allowed for any player, in milliseconds. All policies must have a value set for this property.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MaximumIndividualPlayerLatencyMilliseconds")]
    public int? MaximumIndividualPlayerLatencyMilliseconds { get; init; }

    /// <summary>
    /// The length of time, in seconds, that the policy is enforced while placing a new game session. A null value for this property means that the policy is enforced until the queue times out.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PolicyDurationSeconds")]
    public int? PolicyDurationSeconds { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
