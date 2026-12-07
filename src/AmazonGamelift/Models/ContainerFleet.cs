using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Extensions;
using AmazonGamelift.Core.Models;
using AmazonGamelift.Models.Enums;

namespace AmazonGamelift.Models;

public record ContainerFleet
{
    /// <summary>
    /// A unique identifier for the container fleet to retrieve.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FleetId")]
    public string? FleetId { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) that is assigned to a Amazon GameLift Servers fleet resource and uniquely identifies it. ARNs are unique across all Regions. Format is arn:aws:gamelift:::fleet/fleet-a1234567-b8c9-0d1e-2fa3-b45c6d7e8912. In a GameLift fleet ARN, the resource ID matches the FleetId value.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FleetArn")]
    public string? FleetArn { get; init; }

    /// <summary>
    /// The unique identifier for an Identity and Access Management (IAM) role with permissions to run your containers on resources that are managed by Amazon GameLift Servers. See Set up an IAM service role. This fleet property can't be changed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FleetRoleArn")]
    public string? FleetRoleArn { get; init; }

    /// <summary>
    /// The name of the fleet's game server container group definition, which describes how to deploy containers with your game server build and support software onto each fleet instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GameServerContainerGroupDefinitionName")]
    public string? GameServerContainerGroupDefinitionName { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) that is assigned to the fleet's game server container group. The ARN value also identifies the specific container group definition version in use.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GameServerContainerGroupDefinitionArn")]
    public string? GameServerContainerGroupDefinitionArn { get; init; }

    /// <summary>
    /// The name of the fleet's per-instance container group definition.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PerInstanceContainerGroupDefinitionName")]
    public string? PerInstanceContainerGroupDefinitionName { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) that is assigned to the fleet's per-instance container group. The ARN value also identifies the specific container group definition version in use.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PerInstanceContainerGroupDefinitionArn")]
    public string? PerInstanceContainerGroupDefinitionArn { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstanceConnectionPortRange")]
    public ConnectionPortRange? InstanceConnectionPortRange { get; init; }

    /// <summary>
    /// The IP address ranges and port settings that allow inbound traffic to access game server processes and other processes on this fleet.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstanceInboundPermissions")]
    public IReadOnlyList<IpPermission>? InstanceInboundPermissions { get; init; }

    /// <summary>
    /// The number of times to replicate the game server container group on each fleet instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GameServerContainerGroupsPerInstance")]
    public int? GameServerContainerGroupsPerInstance { get; init; }

    /// <summary>
    /// The calculated maximum number of game server container groups that can be deployed on each fleet instance. The calculation depends on the resource needs of the container group and the CPU and memory resources of the fleet's instance type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MaximumGameServerContainerGroupsPerInstance")]
    public int? MaximumGameServerContainerGroupsPerInstance { get; init; }

    /// <summary>
    /// The Amazon EC2 instance type to use for all instances in the fleet. Instance type determines the computing resources and processing power that's available to host your game servers. This includes CPU, memory, storage, and networking capacity. You can't update this fleet property.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstanceType")]
    public string? InstanceType { get; init; }

    /// <summary>
    /// Indicates whether the fleet uses On-Demand or Spot instances for this fleet. Learn more about when to use On-Demand versus Spot Instances. You can't update this fleet property. By default, this property is set to ON_DEMAND.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BillingType")]
    public BillingType? BillingType { get; init; }

    /// <summary>
    /// A meaningful description of the container fleet.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    /// <summary>
    /// A time stamp indicating when this data object was created. Format is a number expressed in Unix time as milliseconds (for example "1469498468.057").
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreationTime")]
    public DateTimeOffset? CreationTime { get; init; }

    /// <summary>
    /// The name of an Amazon Web Services CloudWatch metric group to add this fleet to. Metric groups aggregate metrics for multiple fleets.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MetricGroups")]
    public IReadOnlyList<string>? MetricGroups { get; init; }

    /// <summary>
    /// Determines whether Amazon GameLift Servers can shut down game sessions on the fleet that are actively running and hosting players. Amazon GameLift Servers might prompt an instance shutdown when scaling down fleet capacity or when retiring unhealthy instances. You can also set game session protection for individual game sessions using UpdateGameSession. NoProtection -- Game sessions can be shut down during active gameplay. FullProtection -- Game sessions in ACTIVE status can't be shut down.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NewGameSessionProtectionPolicy")]
    public NewGameSessionProtectionPolicyAmazonGameLiftContainerFleetApi? NewGameSessionProtectionPolicy { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GameSessionCreationLimitPolicy")]
    public GameSessionCreationLimitPolicy? GameSessionCreationLimitPolicy { get; init; }

    /// <summary>
    /// The current status of the container fleet. PENDING -- A new container fleet has been requested. CREATING -- A new container fleet resource is being created. CREATED -- A new container fleet resource has been created. No fleet instances have been deployed. ACTIVATING -- New container fleet instances are being deployed. ACTIVE -- The container fleet has been deployed and is ready to host game sessions. UPDATING -- The container fleet is being updated. A deployment is in progress. EXPIRED -- The container fleet has been expired. The fleet is scaled down to zero instances and cannot host new game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Status")]
    public StatusAmazonGameLiftContainerFleetApi? Status { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DeploymentDetails")]
    public DeploymentDetails? DeploymentDetails { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LogConfiguration")]
    public LogConfiguration? LogConfiguration { get; init; }

    /// <summary>
    /// Information about the container fleet's remote locations where fleet instances are deployed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LocationAttributes")]
    public IReadOnlyList<ContainerFleetLocationAttributes>? LocationAttributes { get; init; }

    /// <summary>
    /// Indicates whether player gateway is enabled for this container fleet. Player gateway provides benefits such as DDoS protection with negligible impact to latency. If ENABLED or REQUIRED, game clients can use player gateway to connect with the game server. If DISABLED, game clients cannot use player gateway. Instead, they have to directly connect to the game server.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PlayerGatewayMode")]
    public PlayerGatewayModeAmazonGameLiftContainerFleetApi? PlayerGatewayMode { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ContainerFleet? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return FleetId.ValueEquals(other.FleetId)
            && FleetArn.ValueEquals(other.FleetArn)
            && FleetRoleArn.ValueEquals(other.FleetRoleArn)
            && GameServerContainerGroupDefinitionName.ValueEquals(other.GameServerContainerGroupDefinitionName)
            && GameServerContainerGroupDefinitionArn.ValueEquals(other.GameServerContainerGroupDefinitionArn)
            && PerInstanceContainerGroupDefinitionName.ValueEquals(other.PerInstanceContainerGroupDefinitionName)
            && PerInstanceContainerGroupDefinitionArn.ValueEquals(other.PerInstanceContainerGroupDefinitionArn)
            && InstanceConnectionPortRange.ValueEquals(other.InstanceConnectionPortRange)
            && InstanceInboundPermissions.ValueEquals(other.InstanceInboundPermissions)
            && GameServerContainerGroupsPerInstance.ValueEquals(other.GameServerContainerGroupsPerInstance)
            && MaximumGameServerContainerGroupsPerInstance.ValueEquals(
                other.MaximumGameServerContainerGroupsPerInstance)
            && InstanceType.ValueEquals(other.InstanceType)
            && BillingType.ValueEquals(other.BillingType)
            && Description.ValueEquals(other.Description)
            && CreationTime.ValueEquals(other.CreationTime)
            && MetricGroups.ValueEquals(other.MetricGroups)
            && NewGameSessionProtectionPolicy.ValueEquals(other.NewGameSessionProtectionPolicy)
            && GameSessionCreationLimitPolicy.ValueEquals(other.GameSessionCreationLimitPolicy)
            && Status.ValueEquals(other.Status)
            && DeploymentDetails.ValueEquals(other.DeploymentDetails)
            && LogConfiguration.ValueEquals(other.LogConfiguration)
            && LocationAttributes.ValueEquals(other.LocationAttributes)
            && PlayerGatewayMode.ValueEquals(other.PlayerGatewayMode)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(FleetId);
        hash.AddValue(FleetArn);
        hash.AddValue(FleetRoleArn);
        hash.AddValue(GameServerContainerGroupDefinitionName);
        hash.AddValue(GameServerContainerGroupDefinitionArn);
        hash.AddValue(PerInstanceContainerGroupDefinitionName);
        hash.AddValue(PerInstanceContainerGroupDefinitionArn);
        hash.AddValue(InstanceConnectionPortRange);
        hash.AddValue(InstanceInboundPermissions);
        hash.AddValue(GameServerContainerGroupsPerInstance);
        hash.AddValue(MaximumGameServerContainerGroupsPerInstance);
        hash.AddValue(InstanceType);
        hash.AddValue(BillingType);
        hash.AddValue(Description);
        hash.AddValue(CreationTime);
        hash.AddValue(MetricGroups);
        hash.AddValue(NewGameSessionProtectionPolicy);
        hash.AddValue(GameSessionCreationLimitPolicy);
        hash.AddValue(Status);
        hash.AddValue(DeploymentDetails);
        hash.AddValue(LogConfiguration);
        hash.AddValue(LocationAttributes);
        hash.AddValue(PlayerGatewayMode);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
