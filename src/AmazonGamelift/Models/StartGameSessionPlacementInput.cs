using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Extensions;
using AmazonGamelift.Core.Models;

namespace AmazonGamelift.Models;

public record StartGameSessionPlacementInput
{
    /// <summary>
    /// A unique identifier to assign to the new game session placement. This value is developer-defined. The value must be unique across all Regions and cannot be reused.
    /// </summary>
    [JsonPropertyName("PlacementId")]
    public required string PlacementId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Name of the queue to use to place the new game session. You can use either the queue name or ARN value.
    /// </summary>
    [JsonPropertyName("GameSessionQueueName")]
    public required string GameSessionQueueName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A set of key-value pairs that can store custom data in a game session. For example: {"Key": "difficulty", "Value": "novice"}. Avoid using periods (".") in property keys if you plan to search for game sessions by properties. Property keys containing periods cannot be searched and will be filtered out from search results due to search index limitations. If you use SearchGameSessions API, there is a limit of 500 game property keys across all game sessions and all fleets per region. If the limit is exceeded, there will potentially be game session entries missing from SearchGameSessions API results
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GameProperties")]
    public IReadOnlyList<GameProperty>? GameProperties { get; init; }

    /// <summary>
    /// The maximum number of players that can be connected simultaneously to the game session.
    /// </summary>
    [JsonPropertyName("MaximumPlayerSessionCount")]
    public required int MaximumPlayerSessionCount { get; init; }

    /// <summary>
    /// A descriptive label that is associated with a game session. Session names do not need to be unique.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GameSessionName")]
    public string? GameSessionName { get; init; }

    /// <summary>
    /// A set of values, expressed in milliseconds, that indicates the amount of latency that a player experiences when connected to a fleet location (Amazon Web Services Regions or custom locations for Amazon GameLift Servers Anywhere fleets). This information is used to try to place the new game session where it can offer the best possible gameplay experience for the players.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PlayerLatencies")]
    public IReadOnlyList<PlayerLatency>? PlayerLatencies { get; init; }

    /// <summary>
    /// Set of information on each player to create a player session for.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DesiredPlayerSessions")]
    public IReadOnlyList<DesiredPlayerSession>? DesiredPlayerSessions { get; init; }

    /// <summary>
    /// A set of custom game session properties, formatted as a single string value. This data is passed to a game server process with a request to start a new game session. For more information, see Start a game session.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GameSessionData")]
    public string? GameSessionData { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PriorityConfigurationOverride")]
    public PriorityConfigurationOverride? PriorityConfigurationOverride { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(StartGameSessionPlacementInput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return PlacementId.ValueEquals(other.PlacementId)
            && GameSessionQueueName.ValueEquals(other.GameSessionQueueName)
            && GameProperties.ValueEquals(other.GameProperties)
            && MaximumPlayerSessionCount.ValueEquals(other.MaximumPlayerSessionCount)
            && GameSessionName.ValueEquals(other.GameSessionName)
            && PlayerLatencies.ValueEquals(other.PlayerLatencies)
            && DesiredPlayerSessions.ValueEquals(other.DesiredPlayerSessions)
            && GameSessionData.ValueEquals(other.GameSessionData)
            && PriorityConfigurationOverride.ValueEquals(other.PriorityConfigurationOverride)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(PlacementId);
        hash.AddValue(GameSessionQueueName);
        hash.AddValue(GameProperties);
        hash.AddValue(MaximumPlayerSessionCount);
        hash.AddValue(GameSessionName);
        hash.AddValue(PlayerLatencies);
        hash.AddValue(DesiredPlayerSessions);
        hash.AddValue(GameSessionData);
        hash.AddValue(PriorityConfigurationOverride);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
