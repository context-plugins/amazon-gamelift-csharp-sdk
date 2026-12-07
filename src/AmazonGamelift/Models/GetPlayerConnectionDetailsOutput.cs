using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Extensions;
using AmazonGamelift.Core.Models;

namespace AmazonGamelift.Models;

public record GetPlayerConnectionDetailsOutput
{
    /// <summary>
    /// An identifier for the game session that is unique across all regions for which the player connection details were retrieved. The value is always a full ARN in the following format: For Home Region game session - arn:aws:gamelift:::gamesession//. For Remote Location game session - arn:aws:gamelift:::gamesession///.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GameSessionId")]
    public string? GameSessionId { get; init; }

    /// <summary>
    /// A collection of player connection detail objects, one for each requested player.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PlayerConnectionDetails")]
    public IReadOnlyList<PlayerConnectionDetail>? PlayerConnectionDetails { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GetPlayerConnectionDetailsOutput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return GameSessionId.ValueEquals(other.GameSessionId)
            && PlayerConnectionDetails.ValueEquals(other.PlayerConnectionDetails)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(GameSessionId);
        hash.AddValue(PlayerConnectionDetails);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
