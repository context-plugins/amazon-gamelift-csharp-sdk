using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Extensions;
using AmazonGamelift.Core.Models;

namespace AmazonGamelift.Models;

public record DescribeFleetDeploymentOutput
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FleetDeployment")]
    public FleetDeployment? FleetDeployment { get; init; }

    /// <summary>
    /// If the deployment is for a multi-location fleet, the requests returns the deployment status in each fleet location.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LocationalDeployments")]
    public IReadOnlyDictionary<string, LocationalDeployment>? LocationalDeployments
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DescribeFleetDeploymentOutput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return FleetDeployment.ValueEquals(other.FleetDeployment)
            && LocationalDeployments.ValueEquals(other.LocationalDeployments)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(FleetDeployment);
        hash.AddValue(LocationalDeployments);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
