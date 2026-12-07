using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Extensions;
using AmazonGamelift.Core.Models;
using AmazonGamelift.Models.Enums;

namespace AmazonGamelift.Models;

public record UpdateContainerFleetInput
{
    /// <summary>
    /// A unique identifier for the container fleet to update. You can use either the fleet ID or ARN value.
    /// </summary>
    [JsonPropertyName("FleetId")]
    public required string FleetId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name or ARN value of a new game server container group definition to deploy on the fleet. If you're updating the fleet to a specific version of a container group definition, use the ARN value and include the version number. If you're updating the fleet to the latest version of a container group definition, you can use the name value. You can't remove a fleet's game server container group definition, you can only update or replace it with another definition. Update a container group definition by calling UpdateContainerGroupDefinition. This operation creates a ContainerGroupDefinition resou
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GameServerContainerGroupDefinitionName")]
    public string? GameServerContainerGroupDefinitionName { get; init; }

    /// <summary>
    /// The name or ARN value of a new per-instance container group definition to deploy on the fleet. If you're updating the fleet to a specific version of a container group definition, use the ARN value and include the version number. If you're updating the fleet to the latest version of a container group definition, you can use the name value. Update a container group definition by calling UpdateContainerGroupDefinition. This operation creates a ContainerGroupDefinition resource with an incremented version. To remove a fleet's per-instance container group definition, leave this parameter empty and
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PerInstanceContainerGroupDefinitionName")]
    public string? PerInstanceContainerGroupDefinitionName { get; init; }

    /// <summary>
    /// The number of times to replicate the game server container group on each fleet instance. By default, Amazon GameLift Servers calculates the maximum number of game server container groups that can fit on each instance. You can remove this property value to use the calculated value, or set it manually. If you set this number manually, Amazon GameLift Servers uses your value as long as it's less than the calculated maximum.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GameServerContainerGroupsPerInstance")]
    public int? GameServerContainerGroupsPerInstance { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstanceConnectionPortRange")]
    public ConnectionPortRange? InstanceConnectionPortRange { get; init; }

    /// <summary>
    /// A set of ports to add to the container fleet's inbound permissions. The port range must not overlap with the Amazon GameLift Servers reserved port range 4092-4191. This range is reserved for internal Amazon GameLift Servers services.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstanceInboundPermissionAuthorizations")]
    public IReadOnlyList<IpPermission>? InstanceInboundPermissionAuthorizations { get; init; }

    /// <summary>
    /// A set of ports to remove from the container fleet's inbound permissions.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstanceInboundPermissionRevocations")]
    public IReadOnlyList<IpPermission>? InstanceInboundPermissionRevocations { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DeploymentConfiguration")]
    public DeploymentConfiguration? DeploymentConfiguration { get; init; }

    /// <summary>
    /// A meaningful description of the container fleet.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    /// <summary>
    /// The name of an Amazon Web Services CloudWatch metric group to add this fleet to.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MetricGroups")]
    public IReadOnlyList<string>? MetricGroups { get; init; }

    /// <summary>
    /// The game session protection policy to apply to all new game sessions that are started in this fleet. Game sessions that already exist are not affected.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NewGameSessionProtectionPolicy")]
    public NewGameSessionProtectionPolicyUpdateContainerFleetInput? NewGameSessionProtectionPolicy { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GameSessionCreationLimitPolicy")]
    public GameSessionCreationLimitPolicy? GameSessionCreationLimitPolicy { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LogConfiguration")]
    public LogConfiguration? LogConfiguration { get; init; }

    /// <summary>
    /// If set, this update removes a fleet's per-instance container group definition. You can't remove a fleet's game server container group definition.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RemoveAttributes")]
    public IReadOnlyList<RemoveAttribute>? RemoveAttributes { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(UpdateContainerFleetInput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return FleetId.ValueEquals(other.FleetId)
            && GameServerContainerGroupDefinitionName.ValueEquals(other.GameServerContainerGroupDefinitionName)
            && PerInstanceContainerGroupDefinitionName.ValueEquals(other.PerInstanceContainerGroupDefinitionName)
            && GameServerContainerGroupsPerInstance.ValueEquals(other.GameServerContainerGroupsPerInstance)
            && InstanceConnectionPortRange.ValueEquals(other.InstanceConnectionPortRange)
            && InstanceInboundPermissionAuthorizations.ValueEquals(other.InstanceInboundPermissionAuthorizations)
            && InstanceInboundPermissionRevocations.ValueEquals(other.InstanceInboundPermissionRevocations)
            && DeploymentConfiguration.ValueEquals(other.DeploymentConfiguration)
            && Description.ValueEquals(other.Description)
            && MetricGroups.ValueEquals(other.MetricGroups)
            && NewGameSessionProtectionPolicy.ValueEquals(other.NewGameSessionProtectionPolicy)
            && GameSessionCreationLimitPolicy.ValueEquals(other.GameSessionCreationLimitPolicy)
            && LogConfiguration.ValueEquals(other.LogConfiguration)
            && RemoveAttributes.ValueEquals(other.RemoveAttributes)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(FleetId);
        hash.AddValue(GameServerContainerGroupDefinitionName);
        hash.AddValue(PerInstanceContainerGroupDefinitionName);
        hash.AddValue(GameServerContainerGroupsPerInstance);
        hash.AddValue(InstanceConnectionPortRange);
        hash.AddValue(InstanceInboundPermissionAuthorizations);
        hash.AddValue(InstanceInboundPermissionRevocations);
        hash.AddValue(DeploymentConfiguration);
        hash.AddValue(Description);
        hash.AddValue(MetricGroups);
        hash.AddValue(NewGameSessionProtectionPolicy);
        hash.AddValue(GameSessionCreationLimitPolicy);
        hash.AddValue(LogConfiguration);
        hash.AddValue(RemoveAttributes);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
