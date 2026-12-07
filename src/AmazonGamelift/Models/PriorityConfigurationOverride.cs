using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Extensions;
using AmazonGamelift.Core.Models;
using AmazonGamelift.Models.Enums;

namespace AmazonGamelift.Models;

public record PriorityConfigurationOverride
{
    /// <summary>
    /// Instructions for how to proceed if placement fails in every location on the priority override list. Valid strategies include: DEFAULT_AFTER_SINGLE_PASS -- After attempting to place a new game session in every location on the priority override list, try to place a game session in queue's other locations. This is the default behavior. NONE -- Limit placements to locations on the priority override list only.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PlacementFallbackStrategy")]
    public PlacementFallbackStrategy? PlacementFallbackStrategy { get; init; }

    /// <summary>
    /// A prioritized list of hosting locations. The list can include Amazon Web Services Regions (such as us-west-2), local zones, and custom locations (for Anywhere fleets). Each location must be listed only once. For details, see Amazon GameLift Servers service locations.
    /// </summary>
    [JsonPropertyName("LocationOrder")]
    public required IReadOnlyList<string> LocationOrder
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(PriorityConfigurationOverride? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return PlacementFallbackStrategy.ValueEquals(other.PlacementFallbackStrategy)
            && LocationOrder.ValueEquals(other.LocationOrder)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(PlacementFallbackStrategy);
        hash.AddValue(LocationOrder);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
