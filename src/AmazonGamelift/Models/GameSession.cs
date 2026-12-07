using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Extensions;
using AmazonGamelift.Core.Models;
using AmazonGamelift.Models.Enums;

namespace AmazonGamelift.Models;

public record GameSession
{
    /// <summary>
    /// An identifier for the game session that is unique across all regions. The value is always a full ARN in the following format: For Home Region game session - arn:aws:gamelift:::gamesession//. For Remote Location game session - arn:aws:gamelift:::gamesession///.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GameSessionId")]
    public string? GameSessionId { get; init; }

    /// <summary>
    /// A descriptive label that is associated with a game session. Session names do not need to be unique.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Name")]
    public string? Name { get; init; }

    /// <summary>
    /// A unique identifier for the fleet that the game session is running on.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FleetId")]
    public string? FleetId { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) associated with the GameLift fleet that this game session is running on.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FleetArn")]
    public string? FleetArn { get; init; }

    /// <summary>
    /// A time stamp indicating when this data object was created. Format is a number expressed in Unix time as milliseconds (for example "1469498468.057").
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreationTime")]
    public DateTimeOffset? CreationTime { get; init; }

    /// <summary>
    /// A time stamp indicating when this data object was terminated. Format is a number expressed in Unix time as milliseconds (for example "1469498468.057").
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TerminationTime")]
    public DateTimeOffset? TerminationTime { get; init; }

    /// <summary>
    /// Number of players currently in the game session.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CurrentPlayerSessionCount")]
    public int? CurrentPlayerSessionCount { get; init; }

    /// <summary>
    /// The maximum number of players that can be connected simultaneously to the game session.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MaximumPlayerSessionCount")]
    public int? MaximumPlayerSessionCount { get; init; }

    /// <summary>
    /// Current status of the game session. A game session must have an ACTIVE status to have player sessions.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Status")]
    public StatusGameSession? Status { get; init; }

    /// <summary>
    /// Provides additional information about game session status. INTERRUPTED -- The game session was hosted on an EC2 Spot instance that was reclaimed, causing the active game session to be stopped. TRIGGERED_ON_PROCESS_TERMINATE – The game session was stopped by calling TerminateGameSession with the termination mode TRIGGER_ON_PROCESS_TERMINATE. FORCE_TERMINATED – The game session was stopped by calling TerminateGameSession with the termination mode FORCE_TERMINATE.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StatusReason")]
    public StatusReason? StatusReason { get; init; }

    /// <summary>
    /// A set of key-value pairs that can store custom data in a game session. For example: {"Key": "difficulty", "Value": "novice"}. Avoid using periods (".") in property keys if you plan to search for game sessions by properties. Property keys containing periods cannot be searched and will be filtered out from search results due to search index limitations. If you use SearchGameSessions API, there is a limit of 500 game property keys across all game sessions and all fleets per region. If the limit is exceeded, there will potentially be game session entries missing from SearchGameSessions API results
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GameProperties")]
    public IReadOnlyList<GameProperty>? GameProperties { get; init; }

    /// <summary>
    /// The IP address of the game session. To connect to a Amazon GameLift Servers game server, an app needs both the IP address and port number.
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
    /// The port number for the game session. To connect to a Amazon GameLift Servers game server, an app needs both the IP address and port number.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Port")]
    public int? Port { get; init; }

    /// <summary>
    /// Indicates whether the game session is accepting new players.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PlayerSessionCreationPolicy")]
    public PlayerSessionCreationPolicy? PlayerSessionCreationPolicy { get; init; }

    /// <summary>
    /// A unique identifier for a player. This ID is used to enforce a resource protection policy (if one exists), that limits the number of game sessions a player can create.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreatorId")]
    public string? CreatorId { get; init; }

    /// <summary>
    /// A set of custom game session properties, formatted as a single string value. This data is passed to a game server process with a request to start a new game session. For more information, see Start a game session.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GameSessionData")]
    public string? GameSessionData { get; init; }

    /// <summary>
    /// Information about the matchmaking process that resulted in the game session, if matchmaking was used. Data is in JSON syntax, formatted as a string. Information includes the matchmaker ID as well as player attributes and team assignments. For more details on matchmaker data, see Match Data. Matchmaker data is updated whenever new players are added during a successful backfill (see StartMatchBackfill).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MatchmakerData")]
    public string? MatchmakerData { get; init; }

    /// <summary>
    /// The fleet location where the game session is running. This value might specify the fleet's home Region or a remote location. Location is expressed as an Amazon Web Services Region code such as us-west-2.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Location")]
    public string? Location { get; init; }

    /// <summary>
    /// A descriptive label for the compute resource. The compute resource that is hosting the game session. For EC2 fleets, this is the EC2 instance ID. For Container fleets, each game server container group on a fleet instance is assigned a compute name. For Anywhere fleets, this is the custom compute name.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ComputeName")]
    public string? ComputeName { get; init; }

    /// <summary>
    /// Indicates whether player gateway is available for use for this game session. Note, even if a fleet has PlayerGatewayMode configured as ENABLED, player gateway might not be available in a specific location. For more information about locations where player gateway is supported, see Amazon GameLift Servers service locations. Possible values include: ENABLED -- Player gateway is available for routing player connections for this game session. DISABLED -- Player gateway is not available for this game session.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PlayerGatewayStatus")]
    public PlayerGatewayStatusGameSession? PlayerGatewayStatus { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GameSession? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return GameSessionId.ValueEquals(other.GameSessionId)
            && Name.ValueEquals(other.Name)
            && FleetId.ValueEquals(other.FleetId)
            && FleetArn.ValueEquals(other.FleetArn)
            && CreationTime.ValueEquals(other.CreationTime)
            && TerminationTime.ValueEquals(other.TerminationTime)
            && CurrentPlayerSessionCount.ValueEquals(other.CurrentPlayerSessionCount)
            && MaximumPlayerSessionCount.ValueEquals(other.MaximumPlayerSessionCount)
            && Status.ValueEquals(other.Status)
            && StatusReason.ValueEquals(other.StatusReason)
            && GameProperties.ValueEquals(other.GameProperties)
            && IpAddress.ValueEquals(other.IpAddress)
            && DnsName.ValueEquals(other.DnsName)
            && Port.ValueEquals(other.Port)
            && PlayerSessionCreationPolicy.ValueEquals(other.PlayerSessionCreationPolicy)
            && CreatorId.ValueEquals(other.CreatorId)
            && GameSessionData.ValueEquals(other.GameSessionData)
            && MatchmakerData.ValueEquals(other.MatchmakerData)
            && Location.ValueEquals(other.Location)
            && ComputeName.ValueEquals(other.ComputeName)
            && PlayerGatewayStatus.ValueEquals(other.PlayerGatewayStatus)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(GameSessionId);
        hash.AddValue(Name);
        hash.AddValue(FleetId);
        hash.AddValue(FleetArn);
        hash.AddValue(CreationTime);
        hash.AddValue(TerminationTime);
        hash.AddValue(CurrentPlayerSessionCount);
        hash.AddValue(MaximumPlayerSessionCount);
        hash.AddValue(Status);
        hash.AddValue(StatusReason);
        hash.AddValue(GameProperties);
        hash.AddValue(IpAddress);
        hash.AddValue(DnsName);
        hash.AddValue(Port);
        hash.AddValue(PlayerSessionCreationPolicy);
        hash.AddValue(CreatorId);
        hash.AddValue(GameSessionData);
        hash.AddValue(MatchmakerData);
        hash.AddValue(Location);
        hash.AddValue(ComputeName);
        hash.AddValue(PlayerGatewayStatus);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
