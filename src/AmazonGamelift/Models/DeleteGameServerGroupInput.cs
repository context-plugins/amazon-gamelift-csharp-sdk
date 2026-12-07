using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Models;
using AmazonGamelift.Models.Enums;

namespace AmazonGamelift.Models;

public record DeleteGameServerGroupInput
{
    /// <summary>
    /// A unique identifier for the game server group. Use either the name or ARN value.
    /// </summary>
    [JsonPropertyName("GameServerGroupName")]
    public required string GameServerGroupName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The type of delete to perform. Options include the following: SAFE_DELETE – (default) Terminates the game server group and Amazon EC2 Auto Scaling group only when it has no game servers that are in UTILIZED status. FORCE_DELETE – Terminates the game server group, including all active game servers regardless of their utilization status, and the Amazon EC2 Auto Scaling group. RETAIN – Does a safe delete of the game server group but retains the Amazon EC2 Auto Scaling group as is.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DeleteOption")]
    public DeleteOption? DeleteOption { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
