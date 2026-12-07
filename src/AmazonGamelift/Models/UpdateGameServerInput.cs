using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Models;
using AmazonGamelift.Models.Enums;

namespace AmazonGamelift.Models;

public record UpdateGameServerInput
{
    /// <summary>
    /// A unique identifier for the game server group where the game server is running.
    /// </summary>
    [JsonPropertyName("GameServerGroupName")]
    public required string GameServerGroupName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A custom string that uniquely identifies the game server to update.
    /// </summary>
    [JsonPropertyName("GameServerId")]
    public required string GameServerId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A set of custom game server properties, formatted as a single string value. This data is passed to a game client or service when it requests information on game servers.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GameServerData")]
    public string? GameServerData { get; init; }

    /// <summary>
    /// Indicates if the game server is available or is currently hosting gameplay. You can update a game server status from AVAILABLE to UTILIZED, but you can't change the status from UTILIZED to AVAILABLE.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UtilizationStatus")]
    public UtilizationStatusUpdateGameServerInput? UtilizationStatus { get; init; }

    /// <summary>
    /// Indicates health status of the game server. A request that includes this parameter updates the game server's LastHealthCheckTime timestamp.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HealthCheck")]
    public HealthCheck? HealthCheck { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
