using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Extensions;
using AmazonGamelift.Core.Models;
using AmazonGamelift.Models.Enums;

namespace AmazonGamelift.Models;

public record GameSessionPlacement
{
    /// <summary>
    /// A unique identifier for a game session placement.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PlacementId")]
    public string? PlacementId { get; init; }

    /// <summary>
    /// A descriptive label that is associated with game session queue. Queue names must be unique within each Region.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GameSessionQueueName")]
    public string? GameSessionQueueName { get; init; }

    /// <summary>
    /// Current status of the game session placement request. PENDING -- The placement request is in the queue waiting to be processed. Game session properties are not yet final. FULFILLED -- A new game session has been successfully placed. Game session properties are now final. CANCELLED -- The placement request was canceled. TIMED_OUT -- A new game session was not successfully created before the time limit expired. You can resubmit the placement request as needed. FAILED -- Amazon GameLift Servers is not able to complete the process of placing the game session. Common reasons are the game session te
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Status")]
    public StatusGameSessionPlacement? Status { get; init; }

    /// <summary>
    /// A set of key-value pairs that can store custom data in a game session. For example: {"Key": "difficulty", "Value": "novice"}. Avoid using periods (".") in property keys if you plan to search for game sessions by properties. Property keys containing periods cannot be searched and will be filtered out from search results due to search index limitations. If you use SearchGameSessions API, there is a limit of 500 game property keys across all game sessions and all fleets per region. If the limit is exceeded, there will potentially be game session entries missing from SearchGameSessions API results
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GameProperties")]
    public IReadOnlyList<GameProperty>? GameProperties { get; init; }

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
    [JsonPropertyName("GameSessionName")]
    public string? GameSessionName { get; init; }

    /// <summary>
    /// An identifier for the game session that is unique across all regions. The value is always a full ARN in the following format: For Home Region game session - arn:aws:gamelift:::gamesession//. For Remote Location game session - arn:aws:gamelift:::gamesession///. This value is the same as GameSessionArn. This value isn't final until placement status is FULFILLED.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GameSessionId")]
    public string? GameSessionId { get; init; }

    /// <summary>
    /// An identifier for the game session that is unique across all regions. The value is always a full ARN in the following format: For Home Region game session - arn:aws:gamelift:::gamesession//. For Remote Location game session - arn:aws:gamelift:::gamesession///. This value is the same as GameSessionId. This value isn't final until placement status is FULFILLED.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GameSessionArn")]
    public string? GameSessionArn { get; init; }

    /// <summary>
    /// Name of the Region where the game session created by this placement request is running. This value isn't final until placement status is FULFILLED.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GameSessionRegion")]
    public string? GameSessionRegion { get; init; }

    /// <summary>
    /// A set of values, expressed in milliseconds, that indicates the amount of latency that a player experiences when connected to a fleet location (Amazon Web Services Regions or custom locations for Amazon GameLift Servers Anywhere fleets).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PlayerLatencies")]
    public IReadOnlyList<PlayerLatency>? PlayerLatencies { get; init; }

    /// <summary>
    /// Time stamp indicating when this request was placed in the queue. Format is a number expressed in Unix time as milliseconds (for example "1469498468.057").
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StartTime")]
    public DateTimeOffset? StartTime { get; init; }

    /// <summary>
    /// Time stamp indicating when this request was completed, canceled, or timed out.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EndTime")]
    public DateTimeOffset? EndTime { get; init; }

    /// <summary>
    /// The IP address of the game session. To connect to a Amazon GameLift Servers game server, an app needs both the IP address and port number. This value isn't final until placement status is FULFILLED.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IpAddress")]
    public string? IpAddress { get; init; }

    /// <summary>
    /// The DNS identifier assigned to the instance that is running the game session. Values have the following format: TLS-enabled fleets: ..amazongamelift.com. Non-TLS-enabled fleets: ec2-.compute.amazonaws.com. (See Amazon EC2 Instance IP Addressing.) When connecting to a game session that is running on a TLS-enabled fleet, you must use the DNS name, not the IP address.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DnsName")]
    public string? DnsName { get; init; }

    /// <summary>
    /// The port number for the game session. To connect to a Amazon GameLift Servers game server, an app needs both the IP address and port number. This value isn't final until placement status is FULFILLED.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Port")]
    public int? Port { get; init; }

    /// <summary>
    /// A collection of information on player sessions created in response to the game session placement request. These player sessions are created only after a new game session is successfully placed (placement status is FULFILLED). This information includes the player ID, provided in the placement request, and a corresponding player session ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PlacedPlayerSessions")]
    public IReadOnlyList<PlacedPlayerSession>? PlacedPlayerSessions { get; init; }

    /// <summary>
    /// A set of custom game session properties, formatted as a single string value. This data is passed to a game server process with a request to start a new game session. For more information, see Start a game session.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GameSessionData")]
    public string? GameSessionData { get; init; }

    /// <summary>
    /// Information on the matchmaking process for this game. Data is in JSON syntax, formatted as a string. It identifies the matchmaking configuration used to create the match, and contains data on all players assigned to the match, including player attributes and team assignments. For more details on matchmaker data, see Match Data.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MatchmakerData")]
    public string? MatchmakerData { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PriorityConfigurationOverride")]
    public PriorityConfigurationOverride? PriorityConfigurationOverride { get; init; }

    /// <summary>
    /// The current status of player gateway for the game session placement. Note, even if a fleet has PlayerGatewayMode configured as ENABLED, player gateway might not be available in a specific location. For more information about locations where player gateway is supported, see Amazon GameLift Servers service locations. Possible values include: ENABLED -- Player gateway is available for this game session placement. DISABLED -- Player gateway is not available for this game session placement.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PlayerGatewayStatus")]
    public PlayerGatewayStatusGameSessionPlacement? PlayerGatewayStatus { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GameSessionPlacement? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return PlacementId.ValueEquals(other.PlacementId)
            && GameSessionQueueName.ValueEquals(other.GameSessionQueueName)
            && Status.ValueEquals(other.Status)
            && GameProperties.ValueEquals(other.GameProperties)
            && MaximumPlayerSessionCount.ValueEquals(other.MaximumPlayerSessionCount)
            && GameSessionName.ValueEquals(other.GameSessionName)
            && GameSessionId.ValueEquals(other.GameSessionId)
            && GameSessionArn.ValueEquals(other.GameSessionArn)
            && GameSessionRegion.ValueEquals(other.GameSessionRegion)
            && PlayerLatencies.ValueEquals(other.PlayerLatencies)
            && StartTime.ValueEquals(other.StartTime)
            && EndTime.ValueEquals(other.EndTime)
            && IpAddress.ValueEquals(other.IpAddress)
            && DnsName.ValueEquals(other.DnsName)
            && Port.ValueEquals(other.Port)
            && PlacedPlayerSessions.ValueEquals(other.PlacedPlayerSessions)
            && GameSessionData.ValueEquals(other.GameSessionData)
            && MatchmakerData.ValueEquals(other.MatchmakerData)
            && PriorityConfigurationOverride.ValueEquals(other.PriorityConfigurationOverride)
            && PlayerGatewayStatus.ValueEquals(other.PlayerGatewayStatus)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(PlacementId);
        hash.AddValue(GameSessionQueueName);
        hash.AddValue(Status);
        hash.AddValue(GameProperties);
        hash.AddValue(MaximumPlayerSessionCount);
        hash.AddValue(GameSessionName);
        hash.AddValue(GameSessionId);
        hash.AddValue(GameSessionArn);
        hash.AddValue(GameSessionRegion);
        hash.AddValue(PlayerLatencies);
        hash.AddValue(StartTime);
        hash.AddValue(EndTime);
        hash.AddValue(IpAddress);
        hash.AddValue(DnsName);
        hash.AddValue(Port);
        hash.AddValue(PlacedPlayerSessions);
        hash.AddValue(GameSessionData);
        hash.AddValue(MatchmakerData);
        hash.AddValue(PriorityConfigurationOverride);
        hash.AddValue(PlayerGatewayStatus);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
