using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Extensions;
using AmazonGamelift.Core.Models;

namespace AmazonGamelift.Models;

public record DescribeMatchmakingInput
{
    /// <summary>
    /// A unique identifier for a matchmaking ticket. You can include up to 10 ID values.
    /// </summary>
    [JsonPropertyName("TicketIds")]
    public required IReadOnlyList<string> TicketIds
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DescribeMatchmakingInput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return TicketIds.ValueEquals(other.TicketIds)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(TicketIds);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
