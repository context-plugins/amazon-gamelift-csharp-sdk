using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Extensions;
using AmazonGamelift.Core.Models;
using AmazonGamelift.Models.Enums;

namespace AmazonGamelift.Models;

public record UpdateGameSessionInput
{
    /// <summary>
    /// An identifier for the game session that is unique across all regions to update. The value is always a full ARN in the following format: For Home Region game session - arn:aws:gamelift:::gamesession//. For Remote Location game session - arn:aws:gamelift:::gamesession///.
    /// </summary>
    [JsonPropertyName("GameSessionId")]
    public required string GameSessionId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The maximum number of players that can be connected simultaneously to the game session.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MaximumPlayerSessionCount")]
    public int? MaximumPlayerSessionCount { get; init; }

    /// <summary>
    /// A descriptive label that is associated with a game session. Session names do not need to be unique.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Name")]
    public string? Name { get; init; }

    /// <summary>
    /// A policy that determines whether the game session is accepting new players.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PlayerSessionCreationPolicy")]
    public PlayerSessionCreationPolicyUpdateGameSessionInput? PlayerSessionCreationPolicy { get; init; }

    /// <summary>
    /// Game session protection policy to apply to this game session only. NoProtection -- The game session can be terminated during a scale-down event. FullProtection -- If the game session is in an ACTIVE status, it cannot be terminated during a scale-down event.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ProtectionPolicy")]
    public ProtectionPolicyUpdateGameSessionInput? ProtectionPolicy { get; init; }

    /// <summary>
    /// A set of key-value pairs that can store custom data in a game session. For example: {"Key": "difficulty", "Value": "novice"}. You can use this parameter to modify game properties in an active game session. This action adds new properties and modifies existing properties. There is no way to delete properties. For an example, see Update the value of a game property. Avoid using periods (".") in property keys if you plan to search for game sessions by properties. Property keys containing periods cannot be searched and will be filtered out from search results due to search index limitations. If yo
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GameProperties")]
    public IReadOnlyList<GameProperty>? GameProperties { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(UpdateGameSessionInput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return GameSessionId.ValueEquals(other.GameSessionId)
            && MaximumPlayerSessionCount.ValueEquals(other.MaximumPlayerSessionCount)
            && Name.ValueEquals(other.Name)
            && PlayerSessionCreationPolicy.ValueEquals(other.PlayerSessionCreationPolicy)
            && ProtectionPolicy.ValueEquals(other.ProtectionPolicy)
            && GameProperties.ValueEquals(other.GameProperties)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(GameSessionId);
        hash.AddValue(MaximumPlayerSessionCount);
        hash.AddValue(Name);
        hash.AddValue(PlayerSessionCreationPolicy);
        hash.AddValue(ProtectionPolicy);
        hash.AddValue(GameProperties);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
