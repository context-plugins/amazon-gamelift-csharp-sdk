using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Extensions;
using AmazonGamelift.Core.Models;
using AmazonGamelift.Models.Enums;

namespace AmazonGamelift.Models;

public record LocationAttributes
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LocationState")]
    public LocationState? LocationState { get; init; }

    /// <summary>
    /// A list of fleet actions that have been suspended in the fleet location.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StoppedActions")]
    public IReadOnlyList<StoppedAction>? StoppedActions { get; init; }

    /// <summary>
    /// The status of fleet activity updates to the location. The status PENDING_UPDATE indicates that StopFleetActions or StartFleetActions has been requested but the update has not yet been completed for the location.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UpdateStatus")]
    public UpdateStatus? UpdateStatus { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(LocationAttributes? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return LocationState.ValueEquals(other.LocationState)
            && StoppedActions.ValueEquals(other.StoppedActions)
            && UpdateStatus.ValueEquals(other.UpdateStatus)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(LocationState);
        hash.AddValue(StoppedActions);
        hash.AddValue(UpdateStatus);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
