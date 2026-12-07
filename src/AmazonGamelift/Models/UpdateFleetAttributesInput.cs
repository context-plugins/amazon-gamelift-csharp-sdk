using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Extensions;
using AmazonGamelift.Core.Models;
using AmazonGamelift.Models.Enums;

namespace AmazonGamelift.Models;

public record UpdateFleetAttributesInput
{
    /// <summary>
    /// A unique identifier for the fleet to update attribute metadata for. You can use either the fleet ID or ARN value.
    /// </summary>
    [JsonPropertyName("FleetId")]
    public required string FleetId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A descriptive label that is associated with a fleet. Fleet names do not need to be unique.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Name")]
    public string? Name { get; init; }

    /// <summary>
    /// A human-readable description of a fleet.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    /// <summary>
    /// The game session protection policy to apply to all new game sessions created in this fleet. Game sessions that already exist are not affected. You can set protection for individual game sessions using UpdateGameSession . NoProtection -- The game session can be terminated during a scale-down event. FullProtection -- If the game session is in an ACTIVE status, it cannot be terminated during a scale-down event.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NewGameSessionProtectionPolicy")]
    public NewGameSessionProtectionPolicyUpdateFleetAttributesInput? NewGameSessionProtectionPolicy { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ResourceCreationLimitPolicy")]
    public ResourceCreationLimitPolicy? ResourceCreationLimitPolicy { get; init; }

    /// <summary>
    /// The name of a metric group to add this fleet to. Use a metric group in Amazon CloudWatch to aggregate the metrics from multiple fleets. Provide an existing metric group name, or create a new metric group by providing a new name. A fleet can only be in one metric group at a time.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MetricGroups")]
    public IReadOnlyList<string>? MetricGroups { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AnywhereConfiguration")]
    public AnywhereConfiguration? AnywhereConfiguration { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(UpdateFleetAttributesInput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return FleetId.ValueEquals(other.FleetId)
            && Name.ValueEquals(other.Name)
            && Description.ValueEquals(other.Description)
            && NewGameSessionProtectionPolicy.ValueEquals(other.NewGameSessionProtectionPolicy)
            && ResourceCreationLimitPolicy.ValueEquals(other.ResourceCreationLimitPolicy)
            && MetricGroups.ValueEquals(other.MetricGroups)
            && AnywhereConfiguration.ValueEquals(other.AnywhereConfiguration)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(FleetId);
        hash.AddValue(Name);
        hash.AddValue(Description);
        hash.AddValue(NewGameSessionProtectionPolicy);
        hash.AddValue(ResourceCreationLimitPolicy);
        hash.AddValue(MetricGroups);
        hash.AddValue(AnywhereConfiguration);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
