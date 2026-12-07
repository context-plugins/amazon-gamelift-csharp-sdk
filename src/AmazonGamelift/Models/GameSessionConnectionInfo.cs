using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Extensions;
using AmazonGamelift.Core.Models;
using AmazonGamelift.Models.Enums;

namespace AmazonGamelift.Models;

public record GameSessionConnectionInfo
{
    /// <summary>
    /// An identifier for the game session that is unique across all regions. The value is always a full ARN in the following format: For Home Region game session - arn:aws:gamelift:::gamesession//. For Remote Location game session - arn:aws:gamelift:::gamesession///.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GameSessionArn")]
    public string? GameSessionArn { get; init; }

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
    /// A collection of player session IDs, one for each player ID that was included in the original matchmaking request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MatchedPlayerSessions")]
    public IReadOnlyList<MatchedPlayerSession>? MatchedPlayerSessions { get; init; }

    /// <summary>
    /// The current status of player gateway for the game session. Note, even if a fleet has PlayerGatewayMode configured as ENABLED, player gateway might not be available in a specific location. For more information about locations where player gateway is supported, see supported locations. Possible values include: ENABLED -- Player gateway is available for this game session. DISABLED -- Player gateway is not available for this game session.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PlayerGatewayStatus")]
    public PlayerGatewayStatusGameSessionConnectionInfo? PlayerGatewayStatus { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GameSessionConnectionInfo? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return GameSessionArn.ValueEquals(other.GameSessionArn)
            && IpAddress.ValueEquals(other.IpAddress)
            && DnsName.ValueEquals(other.DnsName)
            && Port.ValueEquals(other.Port)
            && MatchedPlayerSessions.ValueEquals(other.MatchedPlayerSessions)
            && PlayerGatewayStatus.ValueEquals(other.PlayerGatewayStatus)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(GameSessionArn);
        hash.AddValue(IpAddress);
        hash.AddValue(DnsName);
        hash.AddValue(Port);
        hash.AddValue(MatchedPlayerSessions);
        hash.AddValue(PlayerGatewayStatus);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
