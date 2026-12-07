using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Extensions;
using AmazonGamelift.Core.Models;

namespace AmazonGamelift.Models;

public record StreamgroupsRequestUpdateStreamGroup
{
    /// <summary>
    /// A set of one or more locations and the streaming capacity for each location.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LocationConfigurations")]
    public IReadOnlyList<GameliftstreamsLocationConfiguration>? LocationConfigurations { get; init; }

    /// <summary>
    /// A descriptive label for the stream group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    /// <summary>
    /// The unique identifier of the Amazon GameLift Streams application that you want to set as the default application in a stream group. The application that you specify must be in READY status. The default application is pre-cached on always-on compute resources, reducing stream startup times. Other applications are automatically cached as needed. Note that this parameter only sets the default application in a stream group. To associate a new application to an existing stream group, you must use AssociateApplications. When you switch default applications in a stream group, it can take up to a few
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DefaultApplicationIdentifier")]
    public string? DefaultApplicationIdentifier { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(StreamgroupsRequestUpdateStreamGroup? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return LocationConfigurations.ValueEquals(other.LocationConfigurations)
            && Description.ValueEquals(other.Description)
            && DefaultApplicationIdentifier.ValueEquals(other.DefaultApplicationIdentifier)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(LocationConfigurations);
        hash.AddValue(Description);
        hash.AddValue(DefaultApplicationIdentifier);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
