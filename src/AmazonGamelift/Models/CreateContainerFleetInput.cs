using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Extensions;
using AmazonGamelift.Core.Models;
using AmazonGamelift.Models.Enums;

namespace AmazonGamelift.Models;

public record CreateContainerFleetInput
{
    /// <summary>
    /// The unique identifier for an Identity and Access Management (IAM) role with permissions to run your containers on resources that are managed by Amazon GameLift Servers. Use an IAM service role with the GameLiftContainerFleetPolicy managed policy attached. For more information, see Set up an IAM service role. You can't change this fleet property after the fleet is created. IAM role ARN values use the following pattern: arn:aws:iam::[Amazon Web Services account]:role/[role name].
    /// </summary>
    [JsonPropertyName("FleetRoleArn")]
    public required string FleetRoleArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A meaningful description of the container fleet.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    /// <summary>
    /// A container group definition resource that describes how to deploy containers with your game server build and support software onto each fleet instance. You can specify the container group definition's name to use the latest version. Alternatively, provide an ARN value with a specific version number. Create a container group definition by calling CreateContainerGroupDefinition. This operation creates a ContainerGroupDefinition resource.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GameServerContainerGroupDefinitionName")]
    public string? GameServerContainerGroupDefinitionName { get; init; }

    /// <summary>
    /// The name of a container group definition resource that describes a set of auxiliary software. A fleet instance has one process for executables in this container group. A per-instance container group is optional. You can update the fleet to add or remove a per-instance container group at any time. You can specify the container group definition's name to use the latest version. Alternatively, provide an ARN value with a specific version number. Create a container group definition by calling https://docs.aws.amazon.com/gamelift/latest/apireference/API_CreateContainerGroupDefinition.html. This ope
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PerInstanceContainerGroupDefinitionName")]
    public string? PerInstanceContainerGroupDefinitionName { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstanceConnectionPortRange")]
    public ConnectionPortRange? InstanceConnectionPortRange { get; init; }

    /// <summary>
    /// The IP address ranges and port settings that allow inbound traffic to access game server processes and other processes on this fleet. As a best practice, when remotely accessing a fleet instance, we recommend opening ports only when you need them and closing them when you're finished. By default, Amazon GameLift Servers calculates an optimal port range based on your fleet configuration. To use the calculated range, don't set this parameter. The values are: Protocol: UDP Port range: 4192 to a number calculated based on your fleet configuration. Amazon GameLift Servers uses the following formula
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstanceInboundPermissions")]
    public IReadOnlyList<IpPermission>? InstanceInboundPermissions { get; init; }

    /// <summary>
    /// The number of times to replicate the game server container group on each fleet instance. By default, Amazon GameLift Servers calculates the maximum number of game server container groups that can fit on each instance. This calculation is based on the CPU and memory resources of the fleet's instance type. To use the calculated maximum, don't set this parameter. If you set this number manually, Amazon GameLift Servers uses your value as long as it's less than the calculated maximum.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GameServerContainerGroupsPerInstance")]
    public int? GameServerContainerGroupsPerInstance { get; init; }

    /// <summary>
    /// The Amazon EC2 instance type to use for all instances in the fleet. For multi-location fleets, the instance type must be available in the home region and all remote locations. Instance type determines the computing resources and processing power that's available to host your game servers. This includes CPU, memory, storage, and networking capacity. By default, Amazon GameLift Servers uses the c5.large instance type. If this instance type does not have sufficient resources for your container groups, you can choose a different instance type that better fits your needs. See Amazon Elastic Compute
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstanceType")]
    public string? InstanceType { get; init; }

    /// <summary>
    /// Indicates whether to use On-Demand or Spot instances for this fleet. Learn more about when to use On-Demand versus Spot Instances. This fleet property can't be changed after the fleet is created. By default, this property is set to ON_DEMAND. You can't update this fleet property later.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BillingType")]
    public BillingTypeCreateContainerFleetInput? BillingType { get; init; }

    /// <summary>
    /// A set of locations to deploy container fleet instances to. You can add any Amazon Web Services Region or Local Zone that's supported by Amazon GameLift Servers. Provide a list of one or more Amazon Web Services Region codes, such as us-west-2, or Local Zone names. Also include the fleet's home Region, which is the Amazon Web Services Region where the fleet is created. For a list of supported Regions and Local Zones, see Amazon GameLift Servers service locations for managed hosting.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Locations")]
    public IReadOnlyList<LocationConfiguration>? Locations { get; init; }

    /// <summary>
    /// The name of an Amazon Web Services CloudWatch metric group to add this fleet to. You can use a metric group to aggregate metrics for multiple fleets. You can specify an existing metric group name or use a new name to create a new metric group. Each fleet can have only one metric group, but you can change this value at any time.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MetricGroups")]
    public IReadOnlyList<string>? MetricGroups { get; init; }

    /// <summary>
    /// Determines whether Amazon GameLift Servers can shut down game sessions on the fleet that are actively running and hosting players. Amazon GameLift Servers might prompt an instance shutdown when scaling down fleet capacity or when retiring unhealthy instances. You can also set game session protection for individual game sessions using UpdateGameSession. NoProtection -- Game sessions can be shut down during active gameplay. FullProtection -- Game sessions in ACTIVE status can't be shut down. By default, this property is set to NoProtection.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NewGameSessionProtectionPolicy")]
    public NewGameSessionProtectionPolicyCreateContainerFleetInput? NewGameSessionProtectionPolicy { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GameSessionCreationLimitPolicy")]
    public GameSessionCreationLimitPolicy? GameSessionCreationLimitPolicy { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LogConfiguration")]
    public LogConfiguration? LogConfiguration { get; init; }

    /// <summary>
    /// A list of labels to assign to the new fleet resource. Tags are developer-defined key-value pairs. Tagging Amazon Web Services resources is useful for resource management, access management and cost allocation. For more information, see Tagging Amazon Web Services Resources in the Amazon Web Services General Reference.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    /// <summary>
    /// Configures player gateway for your fleet. Player gateway provides benefits such as DDoS protection by rate limiting and validating traffic before it reaches game servers, hiding game server IP addresses from players, and providing updated endpoints when relay endpoints become unhealthy. How it works: When enabled, game clients connect to relay endpoints instead of to your game servers. Player gateway validates player gateway tokens and routes traffic to the appropriate game server. Your game backend calls GetPlayerConnectionDetails to retrieve relay endpoints and player gateway tokens for your
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PlayerGatewayMode")]
    public PlayerGatewayModeCreateContainerFleetInput? PlayerGatewayMode { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CreateContainerFleetInput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return FleetRoleArn.ValueEquals(other.FleetRoleArn)
            && Description.ValueEquals(other.Description)
            && GameServerContainerGroupDefinitionName.ValueEquals(other.GameServerContainerGroupDefinitionName)
            && PerInstanceContainerGroupDefinitionName.ValueEquals(other.PerInstanceContainerGroupDefinitionName)
            && InstanceConnectionPortRange.ValueEquals(other.InstanceConnectionPortRange)
            && InstanceInboundPermissions.ValueEquals(other.InstanceInboundPermissions)
            && GameServerContainerGroupsPerInstance.ValueEquals(other.GameServerContainerGroupsPerInstance)
            && InstanceType.ValueEquals(other.InstanceType)
            && BillingType.ValueEquals(other.BillingType)
            && Locations.ValueEquals(other.Locations)
            && MetricGroups.ValueEquals(other.MetricGroups)
            && NewGameSessionProtectionPolicy.ValueEquals(other.NewGameSessionProtectionPolicy)
            && GameSessionCreationLimitPolicy.ValueEquals(other.GameSessionCreationLimitPolicy)
            && LogConfiguration.ValueEquals(other.LogConfiguration)
            && Tags.ValueEquals(other.Tags)
            && PlayerGatewayMode.ValueEquals(other.PlayerGatewayMode)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(FleetRoleArn);
        hash.AddValue(Description);
        hash.AddValue(GameServerContainerGroupDefinitionName);
        hash.AddValue(PerInstanceContainerGroupDefinitionName);
        hash.AddValue(InstanceConnectionPortRange);
        hash.AddValue(InstanceInboundPermissions);
        hash.AddValue(GameServerContainerGroupsPerInstance);
        hash.AddValue(InstanceType);
        hash.AddValue(BillingType);
        hash.AddValue(Locations);
        hash.AddValue(MetricGroups);
        hash.AddValue(NewGameSessionProtectionPolicy);
        hash.AddValue(GameSessionCreationLimitPolicy);
        hash.AddValue(LogConfiguration);
        hash.AddValue(Tags);
        hash.AddValue(PlayerGatewayMode);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
