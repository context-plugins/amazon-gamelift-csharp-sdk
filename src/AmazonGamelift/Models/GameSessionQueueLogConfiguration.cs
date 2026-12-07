using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Extensions;
using AmazonGamelift.Core.Models;

namespace AmazonGamelift.Models;

public record GameSessionQueueLogConfiguration
{
    /// <summary>
    /// The destinations that receive game session placement insight logs for the queue. You can specify up to 3 destinations. Each destination must have a unique ARN.
    /// </summary>
    [JsonPropertyName("DeliveryDestinations")]
    public required IReadOnlyList<LogDeliveryDestination> DeliveryDestinations
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GameSessionQueueLogConfiguration? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DeliveryDestinations.ValueEquals(other.DeliveryDestinations)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(DeliveryDestinations);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
