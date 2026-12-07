using System.Text.Json.Serialization;
using AmazonGamelift.Core.Models;

namespace AmazonGamelift.Models;

public record FleetUtilization
{
    /// <summary>
    /// A unique identifier for the fleet associated with the location.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FleetId")]
    public string? FleetId { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) that is assigned to a Amazon GameLift Servers fleet resource and uniquely identifies it. ARNs are unique across all Regions. Format is arn:aws:gamelift:::fleet/fleet-a1234567-b8c9-0d1e-2fa3-b45c6d7e8912.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FleetArn")]
    public string? FleetArn { get; init; }

    /// <summary>
    /// The number of server processes in ACTIVE status that are currently running across all instances in the fleet location.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ActiveServerProcessCount")]
    public int? ActiveServerProcessCount { get; init; }

    /// <summary>
    /// The number of active game sessions that are currently being hosted across all instances in the fleet location.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ActiveGameSessionCount")]
    public int? ActiveGameSessionCount { get; init; }

    /// <summary>
    /// The number of active player sessions that are currently being hosted across all instances in the fleet location.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CurrentPlayerSessionCount")]
    public int? CurrentPlayerSessionCount { get; init; }

    /// <summary>
    /// The maximum number of players allowed across all game sessions that are currently being hosted across all instances in the fleet location.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MaximumPlayerSessionCount")]
    public int? MaximumPlayerSessionCount { get; init; }

    /// <summary>
    /// The fleet location for the fleet utilization information, expressed as an Amazon Web Services Region code, such as us-west-2.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Location")]
    public string? Location { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
