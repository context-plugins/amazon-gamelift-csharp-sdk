using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Extensions;
using AmazonGamelift.Core.Models;

namespace AmazonGamelift.Models;

public record PlayerConnectionDetail
{
    /// <summary>
    /// A unique identifier for a player associated with this connection.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PlayerId")]
    public string? PlayerId { get; init; }

    /// <summary>
    /// List of connection endpoints for the game client. Your game client uses these IP address(es) and port(s) to connect to the game session. When player gateway is enabled, these are relay endpoints with benefits such as DDoS protection. When disabled, this is the game server endpoint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Endpoints")]
    public IReadOnlyList<PlayerConnectionEndpoint>? Endpoints { get; init; }

    /// <summary>
    /// Access token that your game client must prepend to all traffic sent through player gateway. Player gateway verifies identity and authorizes connection based on this token. This value is empty when player gateway is disabled.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PlayerGatewayToken")]
    public string? PlayerGatewayToken { get; init; }

    /// <summary>
    /// When player gateway is enabled, this is the timestamp indicating when player gateway token expires. Your game backend should call GetPlayerConnectionDetails to retrieve fresh connection information for your game clients before this time. Format is a number expressed in Unix time as milliseconds (for example "1469498468.057"). This value is empty when player gateway is disabled.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Expiration")]
    public DateTimeOffset? Expiration { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(PlayerConnectionDetail? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return PlayerId.ValueEquals(other.PlayerId)
            && Endpoints.ValueEquals(other.Endpoints)
            && PlayerGatewayToken.ValueEquals(other.PlayerGatewayToken)
            && Expiration.ValueEquals(other.Expiration)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(PlayerId);
        hash.AddValue(Endpoints);
        hash.AddValue(PlayerGatewayToken);
        hash.AddValue(Expiration);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
