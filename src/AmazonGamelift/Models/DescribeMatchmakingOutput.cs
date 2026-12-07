using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Extensions;
using AmazonGamelift.Core.Models;

namespace AmazonGamelift.Models;

public record DescribeMatchmakingOutput
{
    /// <summary>
    /// A collection of existing matchmaking ticket objects matching the request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TicketList")]
    public IReadOnlyList<MatchmakingTicket>? TicketList { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DescribeMatchmakingOutput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return TicketList.ValueEquals(other.TicketList)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(TicketList);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
