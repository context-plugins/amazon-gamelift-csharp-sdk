using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Extensions;
using AmazonGamelift.Core.Models;
using AmazonGamelift.Models.Enums;

namespace AmazonGamelift.Models;

public record CreateFleetInput
{
    /// <summary>
    /// A descriptive label that is associated with a fleet. Fleet names do not need to be unique.
    /// </summary>
    [JsonPropertyName("Name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A description for the fleet.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    /// <summary>
    /// The unique identifier for a custom game server build to be deployed to a fleet with compute type EC2. You can use either the build ID or ARN. The build must be uploaded to Amazon GameLift Servers and in READY status. This fleet property can't be changed after the fleet is created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BuildId")]
    public string? BuildId { get; init; }

    /// <summary>
    /// The unique identifier for a Realtime configuration script to be deployed to a fleet with compute type EC2. You can use either the script ID or ARN. Scripts must be uploaded to Amazon GameLift Servers prior to creating the fleet. This fleet property can't be changed after the fleet is created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ScriptId")]
    public string? ScriptId { get; init; }

    /// <summary>
    /// This parameter is no longer used. Specify a server launch path using the RuntimeConfiguration parameter. Requests that use this parameter instead continue to be valid.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ServerLaunchPath")]
    public string? ServerLaunchPath { get; init; }

    /// <summary>
    /// This parameter is no longer used. Specify server launch parameters using the RuntimeConfiguration parameter. Requests that use this parameter instead continue to be valid.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ServerLaunchParameters")]
    public string? ServerLaunchParameters { get; init; }

    /// <summary>
    /// This parameter is no longer used. To specify where Amazon GameLift Servers should store log files once a server process shuts down, use the Amazon GameLift Servers server API ProcessReady() and specify one or more directory paths in logParameters. For more information, see Initialize the server process in the Amazon GameLift Servers Developer Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LogPaths")]
    public IReadOnlyList<string>? LogPaths { get; init; }

    /// <summary>
    /// The Amazon GameLift Servers-supported Amazon EC2 instance type to use with managed EC2 fleets. Instance type determines the computing resources that will be used to host your game servers, including CPU, memory, storage, and networking capacity. See Amazon Elastic Compute Cloud Instance Types for detailed descriptions of Amazon EC2 instance types.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EC2InstanceType")]
    public Ec2InstanceType? Ec2InstanceType { get; init; }

    /// <summary>
    /// The IP address ranges and port settings that allow inbound traffic to access game server processes and other processes on this fleet. Set this parameter for managed EC2 fleets. You can leave this parameter empty when creating the fleet, but you must call https://docs.aws.amazon.com/gamelift/latest/apireference/API_UpdateFleetPortSettings to set it before players can connect to game sessions. As a best practice, we recommend opening ports for remote access only when you need them and closing them when you're finished. For Amazon GameLift Servers Realtime fleets, Amazon GameLift Servers automati
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EC2InboundPermissions")]
    public IReadOnlyList<IpPermission>? Ec2InboundPermissions { get; init; }

    /// <summary>
    /// The status of termination protection for active game sessions on the fleet. By default, this property is set to NoProtection. You can also set game session protection for an individual game session by calling UpdateGameSession. NoProtection - Game sessions can be terminated during active gameplay as a result of a scale-down event. FullProtection - Game sessions in ACTIVE status cannot be terminated during a scale-down event.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NewGameSessionProtectionPolicy")]
    public NewGameSessionProtectionPolicy? NewGameSessionProtectionPolicy { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RuntimeConfiguration")]
    public RuntimeConfiguration? RuntimeConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ResourceCreationLimitPolicy")]
    public ResourceCreationLimitPolicy? ResourceCreationLimitPolicy { get; init; }

    /// <summary>
    /// The name of an Amazon Web Services CloudWatch metric group to add this fleet to. A metric group is used to aggregate the metrics for multiple fleets. You can specify an existing metric group name or set a new name to create a new metric group. A fleet can be included in only one metric group at a time.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MetricGroups")]
    public IReadOnlyList<string>? MetricGroups { get; init; }

    /// <summary>
    /// Used when peering your Amazon GameLift Servers fleet with a VPC, the unique identifier for the Amazon Web Services account that owns the VPC. You can find your account ID in the Amazon Web Services Management Console under account settings.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PeerVpcAwsAccountId")]
    public string? PeerVpcAwsAccountId { get; init; }

    /// <summary>
    /// A unique identifier for a VPC with resources to be accessed by your Amazon GameLift Servers fleet. The VPC must be in the same Region as your fleet. To look up a VPC ID, use the VPC Dashboard in the Amazon Web Services Management Console. Learn more about VPC peering in VPC Peering with Amazon GameLift Servers Fleets.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PeerVpcId")]
    public string? PeerVpcId { get; init; }

    /// <summary>
    /// Indicates whether to use On-Demand or Spot instances for this fleet. By default, this property is set to ON_DEMAND. Learn more about when to use On-Demand versus Spot Instances. This fleet property can't be changed after the fleet is created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FleetType")]
    public FleetType? FleetType { get; init; }

    /// <summary>
    /// A unique identifier for an IAM role that manages access to your Amazon Web Services services. With an instance role ARN set, any application that runs on an instance in this fleet can assume the role, including install scripts, server processes, and daemons (background processes). Create a role or look up a role's ARN by using the IAM dashboard in the Amazon Web Services Management Console. Learn more about using on-box credentials for your game servers at Access external resources from a game server. This fleet property can't be changed after the fleet is created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstanceRoleArn")]
    public string? InstanceRoleArn { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CertificateConfiguration")]
    public CertificateConfiguration? CertificateConfiguration { get; init; }

    /// <summary>
    /// A set of remote locations to deploy additional instances to and manage as a multi-location fleet. Use this parameter when creating a fleet in Amazon Web Services Regions that support multiple locations. You can add any Amazon Web Services Region or Local Zone that's supported by Amazon GameLift Servers. Provide a list of one or more Amazon Web Services Region codes, such as us-west-2, or Local Zone names. When using this parameter, Amazon GameLift Servers requires you to include your home location in the request. For a list of supported Regions and Local Zones, see Amazon GameLift Servers serv
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Locations")]
    public IReadOnlyList<LocationConfiguration>? Locations { get; init; }

    /// <summary>
    /// A list of labels to assign to the new fleet resource. Tags are developer-defined key-value pairs. Tagging Amazon Web Services resources is useful for resource management, access management and cost allocation. For more information, see Tagging Amazon Web Services Resources in the Amazon Web Services General Reference.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    /// <summary>
    /// The type of compute resource used to host your game servers. EC2 – The game server build is deployed to Amazon EC2 instances for cloud hosting. This is the default setting. ANYWHERE – Game servers and supporting software are deployed to compute resources that you provide and manage. With this compute type, you can also set the AnywhereConfiguration parameter.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ComputeType")]
    public ComputeType? ComputeType { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AnywhereConfiguration")]
    public AnywhereConfiguration? AnywhereConfiguration { get; init; }

    /// <summary>
    /// Prompts Amazon GameLift Servers to generate a shared credentials file for the IAM role that's defined in InstanceRoleArn. The shared credentials file is stored on each fleet instance and refreshed as needed. Use shared credentials for applications that are deployed along with the game server executable, if the game server is integrated with server SDK version 5.x. For more information about using shared credentials, see Communicate with other Amazon Web Services resources from your fleets.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstanceRoleCredentialsProvider")]
    public InstanceRoleCredentialsProvider? InstanceRoleCredentialsProvider { get; init; }

    /// <summary>
    /// Configures player gateway for your fleet. Player gateway provides benefits such as DDoS protection by rate limiting and validating traffic before it reaches game servers, hiding game server IP addresses from players, and providing updated endpoints when relay endpoints become unhealthy. Note, player gateway is only available for fleets using server SDK 5.x or later game server builds. How it works: When enabled, game clients connect to relay endpoints instead of to your game servers. Player gateway validates player gateway tokens and routes traffic to the appropriate game server. Your game bac
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PlayerGatewayMode")]
    public PlayerGatewayMode? PlayerGatewayMode { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PlayerGatewayConfiguration")]
    public PlayerGatewayConfiguration? PlayerGatewayConfiguration { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CreateFleetInput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Name.ValueEquals(other.Name)
            && Description.ValueEquals(other.Description)
            && BuildId.ValueEquals(other.BuildId)
            && ScriptId.ValueEquals(other.ScriptId)
            && ServerLaunchPath.ValueEquals(other.ServerLaunchPath)
            && ServerLaunchParameters.ValueEquals(other.ServerLaunchParameters)
            && LogPaths.ValueEquals(other.LogPaths)
            && Ec2InstanceType.ValueEquals(other.Ec2InstanceType)
            && Ec2InboundPermissions.ValueEquals(other.Ec2InboundPermissions)
            && NewGameSessionProtectionPolicy.ValueEquals(other.NewGameSessionProtectionPolicy)
            && RuntimeConfiguration.ValueEquals(other.RuntimeConfiguration)
            && ResourceCreationLimitPolicy.ValueEquals(other.ResourceCreationLimitPolicy)
            && MetricGroups.ValueEquals(other.MetricGroups)
            && PeerVpcAwsAccountId.ValueEquals(other.PeerVpcAwsAccountId)
            && PeerVpcId.ValueEquals(other.PeerVpcId)
            && FleetType.ValueEquals(other.FleetType)
            && InstanceRoleArn.ValueEquals(other.InstanceRoleArn)
            && CertificateConfiguration.ValueEquals(other.CertificateConfiguration)
            && Locations.ValueEquals(other.Locations)
            && Tags.ValueEquals(other.Tags)
            && ComputeType.ValueEquals(other.ComputeType)
            && AnywhereConfiguration.ValueEquals(other.AnywhereConfiguration)
            && InstanceRoleCredentialsProvider.ValueEquals(other.InstanceRoleCredentialsProvider)
            && PlayerGatewayMode.ValueEquals(other.PlayerGatewayMode)
            && PlayerGatewayConfiguration.ValueEquals(other.PlayerGatewayConfiguration)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Name);
        hash.AddValue(Description);
        hash.AddValue(BuildId);
        hash.AddValue(ScriptId);
        hash.AddValue(ServerLaunchPath);
        hash.AddValue(ServerLaunchParameters);
        hash.AddValue(LogPaths);
        hash.AddValue(Ec2InstanceType);
        hash.AddValue(Ec2InboundPermissions);
        hash.AddValue(NewGameSessionProtectionPolicy);
        hash.AddValue(RuntimeConfiguration);
        hash.AddValue(ResourceCreationLimitPolicy);
        hash.AddValue(MetricGroups);
        hash.AddValue(PeerVpcAwsAccountId);
        hash.AddValue(PeerVpcId);
        hash.AddValue(FleetType);
        hash.AddValue(InstanceRoleArn);
        hash.AddValue(CertificateConfiguration);
        hash.AddValue(Locations);
        hash.AddValue(Tags);
        hash.AddValue(ComputeType);
        hash.AddValue(AnywhereConfiguration);
        hash.AddValue(InstanceRoleCredentialsProvider);
        hash.AddValue(PlayerGatewayMode);
        hash.AddValue(PlayerGatewayConfiguration);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
