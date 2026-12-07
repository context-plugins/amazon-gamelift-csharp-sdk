using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Models;

namespace AmazonGamelift.Models;

public record DescribeGameServerGroupInput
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

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
