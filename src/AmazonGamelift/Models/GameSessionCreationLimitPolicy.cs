using System.Text.Json.Serialization;
using AmazonGamelift.Core.Models;

namespace AmazonGamelift.Models;

public record GameSessionCreationLimitPolicy
{
    /// <summary>
    /// A policy that puts limits on the number of game sessions that a player can create within a specified span of time. With this policy, you can control players' ability to consume available resources. The policy evaluates when a player tries to create a new game session. On receiving a CreateGameSession request, Amazon GameLift Servers checks that the player (identified by CreatorId) has created fewer than the game session limit in the specified time period.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NewGameSessionsPerCreator")]
    public int? NewGameSessionsPerCreator { get; init; }

    /// <summary>
    /// The time span used in evaluating the resource creation limit policy.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PolicyPeriodInMinutes")]
    public int? PolicyPeriodInMinutes { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
