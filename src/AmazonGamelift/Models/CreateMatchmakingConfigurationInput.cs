using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Extensions;
using AmazonGamelift.Core.Models;
using AmazonGamelift.Models.Enums;

namespace AmazonGamelift.Models;

public record CreateMatchmakingConfigurationInput
{
    /// <summary>
    /// A unique identifier for the matchmaking configuration. This name is used to identify the configuration associated with a matchmaking request or ticket.
    /// </summary>
    [JsonPropertyName("Name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A human-readable description of the matchmaking configuration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) that is assigned to a Amazon GameLift Servers game session queue resource and uniquely identifies it. ARNs are unique across all Regions. Format is arn:aws:gamelift:::gamesessionqueue/. Queues can be located in any Region. Queues are used to start new Amazon GameLift Servers-hosted game sessions for matches that are created with this matchmaking configuration. A matchmaking configuration supports only one queue; if you specify more than one ARN, the request fails with an InvalidRequestException. If FlexMatchMode is set to STANDALONE, do not set this parameter.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GameSessionQueueArns")]
    public IReadOnlyList<string>? GameSessionQueueArns { get; init; }

    /// <summary>
    /// The maximum duration, in seconds, that a matchmaking ticket can remain in process before timing out. Requests that fail due to timing out can be resubmitted as needed.
    /// </summary>
    [JsonPropertyName("RequestTimeoutSeconds")]
    public required int RequestTimeoutSeconds { get; init; }

    /// <summary>
    /// The length of time (in seconds) to wait for players to accept a proposed match, if acceptance is required.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AcceptanceTimeoutSeconds")]
    public int? AcceptanceTimeoutSeconds { get; init; }

    /// <summary>
    /// A flag that determines whether a match that was created with this configuration must be accepted by the matched players. To require acceptance, set to TRUE. With this option enabled, matchmaking tickets use the status REQUIRES_ACCEPTANCE to indicate when a completed potential match is waiting for player acceptance.
    /// </summary>
    [JsonPropertyName("AcceptanceRequired")]
    public required bool AcceptanceRequired { get; init; }

    /// <summary>
    /// A unique identifier for the matchmaking rule set to use with this configuration. You can use either the rule set name or ARN value. A matchmaking configuration can only use rule sets that are defined in the same Region.
    /// </summary>
    [JsonPropertyName("RuleSetName")]
    public required string RuleSetName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// An SNS topic ARN that is set up to receive matchmaking notifications. See Setting up notifications for matchmaking for more information.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NotificationTarget")]
    public string? NotificationTarget { get; init; }

    /// <summary>
    /// The number of player slots in a match to keep open for future players. For example, if the configuration's rule set specifies a match for a single 12-person team, and the additional player count is set to 2, only 10 players are selected for the match. This parameter is not used if FlexMatchMode is set to STANDALONE.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AdditionalPlayerCount")]
    public int? AdditionalPlayerCount { get; init; }

    /// <summary>
    /// Information to be added to all events related to this matchmaking configuration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CustomEventData")]
    public string? CustomEventData { get; init; }

    /// <summary>
    /// A set of key-value pairs that can store custom data in a game session. For example: {"Key": "difficulty", "Value": "novice"}. This information is added to the new GameSession object that is created for a successful match. This parameter is not used if FlexMatchMode is set to STANDALONE. Avoid using periods (".") in property keys if you plan to search for game sessions by properties. Property keys containing periods cannot be searched and will be filtered out from search results due to search index limitations. If you use SearchGameSessions API, there is a limit of 500 game property keys across
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GameProperties")]
    public IReadOnlyList<GameProperty>? GameProperties { get; init; }

    /// <summary>
    /// A set of custom game session properties, formatted as a single string value. This data is passed to a game server process with a request to start a new game session. For more information, see Start a game session. This information is added to the new GameSession object that is created for a successful match. This parameter is not used if FlexMatchMode is set to STANDALONE.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GameSessionData")]
    public string? GameSessionData { get; init; }

    /// <summary>
    /// The method used to backfill game sessions that are created with this matchmaking configuration. Specify MANUAL when your game manages backfill requests manually or does not use the match backfill feature. Specify AUTOMATIC to have Amazon GameLift Servers create a backfill request whenever a game session has one or more open slots. Learn more about manual and automatic backfill in Backfill Existing Games with FlexMatch. Automatic backfill is not available when FlexMatchMode is set to STANDALONE.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BackfillMode")]
    public BackfillMode? BackfillMode { get; init; }

    /// <summary>
    /// Indicates whether this matchmaking configuration is being used with Amazon GameLift Servers hosting or as a standalone matchmaking solution. STANDALONE - FlexMatch forms matches and returns match information, including players and team assignments, in a MatchmakingSucceeded event. WITH_QUEUE - FlexMatch forms matches and uses the specified Amazon GameLift Servers queue to start a game session for the match.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FlexMatchMode")]
    public FlexMatchMode? FlexMatchMode { get; init; }

    /// <summary>
    /// A list of labels to assign to the new matchmaking configuration resource. Tags are developer-defined key-value pairs. Tagging Amazon Web Services resources is useful for resource management, access management and cost allocation. For more information, see Tagging Amazon Web Services Resources in the Amazon Web Services General Reference.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CreateMatchmakingConfigurationInput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Name.ValueEquals(other.Name)
            && Description.ValueEquals(other.Description)
            && GameSessionQueueArns.ValueEquals(other.GameSessionQueueArns)
            && RequestTimeoutSeconds.ValueEquals(other.RequestTimeoutSeconds)
            && AcceptanceTimeoutSeconds.ValueEquals(other.AcceptanceTimeoutSeconds)
            && AcceptanceRequired.ValueEquals(other.AcceptanceRequired)
            && RuleSetName.ValueEquals(other.RuleSetName)
            && NotificationTarget.ValueEquals(other.NotificationTarget)
            && AdditionalPlayerCount.ValueEquals(other.AdditionalPlayerCount)
            && CustomEventData.ValueEquals(other.CustomEventData)
            && GameProperties.ValueEquals(other.GameProperties)
            && GameSessionData.ValueEquals(other.GameSessionData)
            && BackfillMode.ValueEquals(other.BackfillMode)
            && FlexMatchMode.ValueEquals(other.FlexMatchMode)
            && Tags.ValueEquals(other.Tags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Name);
        hash.AddValue(Description);
        hash.AddValue(GameSessionQueueArns);
        hash.AddValue(RequestTimeoutSeconds);
        hash.AddValue(AcceptanceTimeoutSeconds);
        hash.AddValue(AcceptanceRequired);
        hash.AddValue(RuleSetName);
        hash.AddValue(NotificationTarget);
        hash.AddValue(AdditionalPlayerCount);
        hash.AddValue(CustomEventData);
        hash.AddValue(GameProperties);
        hash.AddValue(GameSessionData);
        hash.AddValue(BackfillMode);
        hash.AddValue(FlexMatchMode);
        hash.AddValue(Tags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
