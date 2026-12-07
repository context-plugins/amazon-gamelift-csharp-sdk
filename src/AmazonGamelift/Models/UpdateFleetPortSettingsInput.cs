using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Extensions;
using AmazonGamelift.Core.Models;

namespace AmazonGamelift.Models;

public record UpdateFleetPortSettingsInput
{
    /// <summary>
    /// A unique identifier for the fleet to update port settings for. You can use either the fleet ID or ARN value.
    /// </summary>
    [JsonPropertyName("FleetId")]
    public required string FleetId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A collection of port settings to be added to the fleet resource.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InboundPermissionAuthorizations")]
    public IReadOnlyList<IpPermission>? InboundPermissionAuthorizations { get; init; }

    /// <summary>
    /// A collection of port settings to be removed from the fleet resource.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InboundPermissionRevocations")]
    public IReadOnlyList<IpPermission>? InboundPermissionRevocations { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(UpdateFleetPortSettingsInput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return FleetId.ValueEquals(other.FleetId)
            && InboundPermissionAuthorizations.ValueEquals(other.InboundPermissionAuthorizations)
            && InboundPermissionRevocations.ValueEquals(other.InboundPermissionRevocations)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(FleetId);
        hash.AddValue(InboundPermissionAuthorizations);
        hash.AddValue(InboundPermissionRevocations);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
