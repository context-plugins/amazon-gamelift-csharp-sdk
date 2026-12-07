using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Extensions;
using AmazonGamelift.Core.Models;
using AmazonGamelift.Models.Enums;

namespace AmazonGamelift.Models;

public record AcceptMatchInput
{
    /// <summary>
    /// A unique identifier for a matchmaking ticket. The ticket must be in status REQUIRES_ACCEPTANCE; otherwise this request will fail.
    /// </summary>
    [JsonPropertyName("TicketId")]
    public required string TicketId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A unique identifier for a player delivering the response. This parameter can include one or multiple player IDs.
    /// </summary>
    [JsonPropertyName("PlayerIds")]
    public required IReadOnlyList<string> PlayerIds
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Player response to the proposed match.
    /// </summary>
    [JsonPropertyName("AcceptanceType")]
    public required AcceptanceType AcceptanceType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AcceptMatchInput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return TicketId.ValueEquals(other.TicketId)
            && PlayerIds.ValueEquals(other.PlayerIds)
            && AcceptanceType.ValueEquals(other.AcceptanceType)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(TicketId);
        hash.AddValue(PlayerIds);
        hash.AddValue(AcceptanceType);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
