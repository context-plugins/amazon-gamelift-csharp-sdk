using System.Text.Json.Serialization;
using AmazonGamelift.Core.Models;

namespace AmazonGamelift.Models;

public record GameServerContainerGroupCounts
{
    /// <summary>
    /// The number of container groups that are starting up but haven't yet registered.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PENDING")]
    public int? Pending { get; init; }

    /// <summary>
    /// The number of container groups that have active game sessions.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ACTIVE")]
    public int? Active { get; init; }

    /// <summary>
    /// The number of container groups that have no active game sessions.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IDLE")]
    public int? Idle { get; init; }

    /// <summary>
    /// The number of container groups that are in the process of shutting down.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TERMINATING")]
    public int? Terminating { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
