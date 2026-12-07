using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Extensions;
using AmazonGamelift.Core.Models;
using AmazonGamelift.Models.Enums;

namespace AmazonGamelift.Models;

public record MatchmakingConfiguration
{
    /// <summary>
    /// A unique identifier for the matchmaking configuration. This name is used to identify the configuration associated with a matchmaking request or ticket.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Name")]
    public string? Name { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) that is assigned to a Amazon GameLift Servers matchmaking configuration resource and uniquely identifies it. ARNs are unique across all Regions. Format is arn:aws:gamelift:::matchmakingconfiguration/. In a Amazon GameLift Servers configuration ARN, the resource ID matches the Name value.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ConfigurationArn")]
    public string? ConfigurationArn { get; init; }

    /// <summary>
    /// A descriptive label that is associated with matchmaking configuration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) that is assigned to a Amazon GameLift Servers game session queue resource and uniquely identifies it. ARNs are unique across all Regions. Format is arn:aws:gamelift:::gamesessionqueue/. Queues can be located in any Region. Queues are used to start new Amazon GameLift Servers-hosted game sessions for matches that are created with this matchmaking configuration. This property is not set when FlexMatchMode is set to STANDALONE.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GameSessionQueueArns")]
    public IReadOnlyList<string>? GameSessionQueueArns { get; init; }

    /// <summary>
    /// The maximum duration, in seconds, that a matchmaking ticket can remain in process before timing out. Requests that fail due to timing out can be resubmitted as needed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RequestTimeoutSeconds")]
    public int? RequestTimeoutSeconds { get; init; }

    /// <summary>
    /// The length of time (in seconds) to wait for players to accept a proposed match, if acceptance is required. If any player rejects the match or fails to accept before the timeout, the ticket continues to look for an acceptable match.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AcceptanceTimeoutSeconds")]
    public int? AcceptanceTimeoutSeconds { get; init; }

    /// <summary>
    /// A flag that indicates whether a match that was created with this configuration must be accepted by the matched players. To require acceptance, set to TRUE. When this option is enabled, matchmaking tickets use the status REQUIRES_ACCEPTANCE to indicate when a completed potential match is waiting for player acceptance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AcceptanceRequired")]
    public bool? AcceptanceRequired { get; init; }

    /// <summary>
    /// A unique identifier for the matchmaking rule set to use with this configuration. A matchmaking configuration can only use rule sets that are defined in the same Region.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RuleSetName")]
    public string? RuleSetName { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) associated with the GameLift matchmaking rule set resource that this configuration uses.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RuleSetArn")]
    public string? RuleSetArn { get; init; }

    /// <summary>
    /// An SNS topic ARN that is set up to receive matchmaking notifications.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NotificationTarget")]
    public string? NotificationTarget { get; init; }

    /// <summary>
    /// The number of player slots in a match to keep open for future players. For example, if the configuration's rule set specifies a match for a single 12-person team, and the additional player count is set to 2, only 10 players are selected for the match. This parameter is not used when FlexMatchMode is set to STANDALONE.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AdditionalPlayerCount")]
    public int? AdditionalPlayerCount { get; init; }

    /// <summary>
    /// Information to attach to all events related to the matchmaking configuration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CustomEventData")]
    public string? CustomEventData { get; init; }

    /// <summary>
    /// A time stamp indicating when this data object was created. Format is a number expressed in Unix time as milliseconds (for example "1469498468.057").
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreationTime")]
    public DateTimeOffset? CreationTime { get; init; }

    /// <summary>
    /// A set of key-value pairs that can store custom data in a game session. For example: {"Key": "difficulty", "Value": "novice"}. This information is added to the new GameSession object that is created for a successful match. This parameter is not used when FlexMatchMode is set to STANDALONE. Avoid using periods (".") in property keys if you plan to search for game sessions by properties. Property keys containing periods cannot be searched and will be filtered out from search results due to search index limitations. If you use SearchGameSessions API, there is a limit of 500 game property keys acro
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GameProperties")]
    public IReadOnlyList<GameProperty>? GameProperties { get; init; }

    /// <summary>
    /// A set of custom game session properties, formatted as a single string value. This data is passed to a game server process with a request to start a new game session. For more information, see Start a game session. This information is added to the new GameSession object that is created for a successful match. This parameter is not used when FlexMatchMode is set to STANDALONE.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GameSessionData")]
    public string? GameSessionData { get; init; }

    /// <summary>
    /// The method used to backfill game sessions created with this matchmaking configuration. MANUAL indicates that the game makes backfill requests or does not use the match backfill feature. AUTOMATIC indicates that GameLift creates backfill requests whenever a game session has one or more open slots. Learn more about manual and automatic backfill in Backfill existing games with FlexMatch. Automatic backfill is not available when FlexMatchMode is set to STANDALONE.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BackfillMode")]
    public BackfillModeMatchmakingConfiguration? BackfillMode { get; init; }

    /// <summary>
    /// Indicates whether this matchmaking configuration is being used with Amazon GameLift Servers hosting or as a standalone matchmaking solution. STANDALONE - FlexMatch forms matches and returns match information, including players and team assignments, in a MatchmakingSucceeded event. WITH_QUEUE - FlexMatch forms matches and uses the specified Amazon GameLift Servers queue to start a game session for the match.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FlexMatchMode")]
    public FlexMatchMode? FlexMatchMode { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(MatchmakingConfiguration? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Name.ValueEquals(other.Name)
            && ConfigurationArn.ValueEquals(other.ConfigurationArn)
            && Description.ValueEquals(other.Description)
            && GameSessionQueueArns.ValueEquals(other.GameSessionQueueArns)
            && RequestTimeoutSeconds.ValueEquals(other.RequestTimeoutSeconds)
            && AcceptanceTimeoutSeconds.ValueEquals(other.AcceptanceTimeoutSeconds)
            && AcceptanceRequired.ValueEquals(other.AcceptanceRequired)
            && RuleSetName.ValueEquals(other.RuleSetName)
            && RuleSetArn.ValueEquals(other.RuleSetArn)
            && NotificationTarget.ValueEquals(other.NotificationTarget)
            && AdditionalPlayerCount.ValueEquals(other.AdditionalPlayerCount)
            && CustomEventData.ValueEquals(other.CustomEventData)
            && CreationTime.ValueEquals(other.CreationTime)
            && GameProperties.ValueEquals(other.GameProperties)
            && GameSessionData.ValueEquals(other.GameSessionData)
            && BackfillMode.ValueEquals(other.BackfillMode)
            && FlexMatchMode.ValueEquals(other.FlexMatchMode)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Name);
        hash.AddValue(ConfigurationArn);
        hash.AddValue(Description);
        hash.AddValue(GameSessionQueueArns);
        hash.AddValue(RequestTimeoutSeconds);
        hash.AddValue(AcceptanceTimeoutSeconds);
        hash.AddValue(AcceptanceRequired);
        hash.AddValue(RuleSetName);
        hash.AddValue(RuleSetArn);
        hash.AddValue(NotificationTarget);
        hash.AddValue(AdditionalPlayerCount);
        hash.AddValue(CustomEventData);
        hash.AddValue(CreationTime);
        hash.AddValue(GameProperties);
        hash.AddValue(GameSessionData);
        hash.AddValue(BackfillMode);
        hash.AddValue(FlexMatchMode);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
