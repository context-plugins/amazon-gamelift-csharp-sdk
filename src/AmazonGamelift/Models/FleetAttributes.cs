using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Extensions;
using AmazonGamelift.Core.Models;
using AmazonGamelift.Models.Enums;

namespace AmazonGamelift.Models;

public record FleetAttributes
{
    /// <summary>
    /// A unique identifier for the fleet.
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
    /// Indicates whether the fleet uses On-Demand or Spot instances. For more information, see On-Demand versus Spot Instances. This fleet property can't be changed after the fleet is created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FleetType")]
    public FleetTypeFleetAttributes? FleetType { get; init; }

    /// <summary>
    /// The Amazon EC2 instance type that the fleet uses. Instance type determines the computing resources of each instance in the fleet, including CPU, memory, storage, and networking capacity. See Amazon Elastic Compute Cloud Instance Types for detailed descriptions. This attribute is used with fleets where ComputeType is EC2.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstanceType")]
    public InstanceType? InstanceType { get; init; }

    /// <summary>
    /// A human-readable description of the fleet.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    /// <summary>
    /// A descriptive label that is associated with a fleet. Fleet names do not need to be unique.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Name")]
    public string? Name { get; init; }

    /// <summary>
    /// A time stamp indicating when this data object was created. Format is a number expressed in Unix time as milliseconds (for example "1469498468.057").
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreationTime")]
    public DateTimeOffset? CreationTime { get; init; }

    /// <summary>
    /// A time stamp indicating when this data object was terminated. Format is a number expressed in Unix time as milliseconds (for example "1469498468.057").
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TerminationTime")]
    public DateTimeOffset? TerminationTime { get; init; }

    /// <summary>
    /// Current status of the fleet. Possible fleet statuses include the following: NEW -- A new fleet resource has been defined and Amazon GameLift Servers has started creating the fleet. Desired instances is set to 1. DOWNLOADING/VALIDATING/BUILDING -- Amazon GameLift Servers is downloading the game server build, running install scripts, and then validating the build files. When complete, Amazon GameLift Servers launches a fleet instance. ACTIVATING -- Amazon GameLift Servers is launching a game server process and testing its connectivity with the Amazon GameLift Servers service. ACTIVE -- The fleet
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Status")]
    public StatusFleetAttributes? Status { get; init; }

    /// <summary>
    /// A unique identifier for the build resource that is deployed on instances in this fleet. This attribute is used with fleets where ComputeType is "EC2".
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BuildId")]
    public string? BuildId { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) associated with the Amazon GameLift Servers build resource that is deployed on instances in this fleet. In a GameLift build ARN, the resource ID matches the BuildId value. This attribute is used with fleets where ComputeType is "EC2".
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BuildArn")]
    public string? BuildArn { get; init; }

    /// <summary>
    /// A unique identifier for the Realtime script resource that is deployed on instances in this fleet. This attribute is used with fleets where ComputeType is "EC2".
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ScriptId")]
    public string? ScriptId { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) associated with the GameLift script resource that is deployed on instances in this fleet. In a GameLift script ARN, the resource ID matches the ScriptId value.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ScriptArn")]
    public string? ScriptArn { get; init; }

    /// <summary>
    /// This parameter is no longer used. Server launch paths are now defined using the fleet's RuntimeConfiguration. Requests that use this parameter continue to be valid.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ServerLaunchPath")]
    public string? ServerLaunchPath { get; init; }

    /// <summary>
    /// This parameter is no longer used. Server launch parameters are now defined using the fleet's runtime configuration. Requests that use this parameter continue to be valid.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ServerLaunchParameters")]
    public string? ServerLaunchParameters { get; init; }

    /// <summary>
    /// This parameter is no longer used. Game session log paths are now defined using the Amazon GameLift Servers server API ProcessReady() logParameters. See more information in the Server API Reference.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LogPaths")]
    public IReadOnlyList<string>? LogPaths { get; init; }

    /// <summary>
    /// The type of game session protection to set on all new instances that are started in the fleet. This attribute is used with fleets where ComputeType is EC2. NoProtection -- The game session can be terminated during a scale-down event. FullProtection -- If the game session is in an ACTIVE status, it cannot be terminated during a scale-down event.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NewGameSessionProtectionPolicy")]
    public NewGameSessionProtectionPolicyFleetAttributes? NewGameSessionProtectionPolicy { get; init; }

    /// <summary>
    /// The operating system of the fleet's computing resources. A fleet's operating system is determined by the OS of the build or script that is deployed on this fleet. This attribute is used with fleets where ComputeType is EC2. Amazon Linux 2 (AL2) will reach end of support on 6/30/2026. See more details in the Amazon Linux 2 FAQs. For game servers that are hosted on AL2 and use server SDK version 4.x for Amazon GameLift Servers, first update the game server build to server SDK 5.x, and then deploy to AL2023 instances. See Migrate to server SDK version 5.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OperatingSystem")]
    public OperatingSystemFleetAttributes? OperatingSystem { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ResourceCreationLimitPolicy")]
    public ResourceCreationLimitPolicy? ResourceCreationLimitPolicy { get; init; }

    /// <summary>
    /// Name of a metric group that metrics for this fleet are added to. In Amazon CloudWatch, you can view aggregated metrics for fleets that are in a metric group. A fleet can be included in only one metric group at a time. This attribute is used with fleets where ComputeType is EC2.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MetricGroups")]
    public IReadOnlyList<string>? MetricGroups { get; init; }

    /// <summary>
    /// A list of fleet activity that has been suspended using StopFleetActions. This includes fleet auto-scaling. This attribute is used with fleets where ComputeType is EC2.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StoppedActions")]
    public IReadOnlyList<StoppedAction>? StoppedActions { get; init; }

    /// <summary>
    /// A unique identifier for an IAM role that manages access to your Amazon Web Services services. With an instance role ARN set, any application that runs on an instance in this fleet can assume the role, including install scripts, server processes, and daemons (background processes). Create a role or look up a role's ARN by using the IAM dashboard in the Amazon Web Services Management Console. Learn more about using on-box credentials for your game servers at Access external resources from a game server. This attribute is used with fleets where ComputeType is EC2.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstanceRoleArn")]
    public string? InstanceRoleArn { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CertificateConfiguration")]
    public CertificateConfiguration? CertificateConfiguration { get; init; }

    /// <summary>
    /// The type of compute resource used to host your game servers. You can use your own compute resources with Amazon GameLift Servers Anywhere or use Amazon EC2 instances with managed Amazon GameLift Servers.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ComputeType")]
    public ComputeTypeFleetAttributes? ComputeType { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AnywhereConfiguration")]
    public AnywhereConfiguration? AnywhereConfiguration { get; init; }

    /// <summary>
    /// Indicates that fleet instances maintain a shared credentials file for the IAM role defined in InstanceRoleArn. Shared credentials allow applications that are deployed with the game server executable to communicate with other Amazon Web Services resources. This property is used only when the game server is integrated with the server SDK version 5.x. For more information about using shared credentials, see Communicate with other Amazon Web Services resources from your fleets. This attribute is used with fleets where ComputeType is EC2.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstanceRoleCredentialsProvider")]
    public InstanceRoleCredentialsProviderFleetAttributes? InstanceRoleCredentialsProvider { get; init; }

    /// <summary>
    /// Indicates whether player gateway is enabled for this fleet. Player gateway provides benefits such as DDoS protection with negligible impact to latency. If ENABLED or REQUIRED, game clients can use player gateway to connect with the game server. If DISABLED, game clients cannot use player gateway. Instead, they have to directly connect to the game server.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PlayerGatewayMode")]
    public PlayerGatewayModeFleetAttributes? PlayerGatewayMode { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PlayerGatewayConfiguration")]
    public PlayerGatewayConfiguration? PlayerGatewayConfiguration { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(FleetAttributes? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return FleetId.ValueEquals(other.FleetId)
            && FleetArn.ValueEquals(other.FleetArn)
            && FleetType.ValueEquals(other.FleetType)
            && InstanceType.ValueEquals(other.InstanceType)
            && Description.ValueEquals(other.Description)
            && Name.ValueEquals(other.Name)
            && CreationTime.ValueEquals(other.CreationTime)
            && TerminationTime.ValueEquals(other.TerminationTime)
            && Status.ValueEquals(other.Status)
            && BuildId.ValueEquals(other.BuildId)
            && BuildArn.ValueEquals(other.BuildArn)
            && ScriptId.ValueEquals(other.ScriptId)
            && ScriptArn.ValueEquals(other.ScriptArn)
            && ServerLaunchPath.ValueEquals(other.ServerLaunchPath)
            && ServerLaunchParameters.ValueEquals(other.ServerLaunchParameters)
            && LogPaths.ValueEquals(other.LogPaths)
            && NewGameSessionProtectionPolicy.ValueEquals(other.NewGameSessionProtectionPolicy)
            && OperatingSystem.ValueEquals(other.OperatingSystem)
            && ResourceCreationLimitPolicy.ValueEquals(other.ResourceCreationLimitPolicy)
            && MetricGroups.ValueEquals(other.MetricGroups)
            && StoppedActions.ValueEquals(other.StoppedActions)
            && InstanceRoleArn.ValueEquals(other.InstanceRoleArn)
            && CertificateConfiguration.ValueEquals(other.CertificateConfiguration)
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
        hash.AddValue(FleetId);
        hash.AddValue(FleetArn);
        hash.AddValue(FleetType);
        hash.AddValue(InstanceType);
        hash.AddValue(Description);
        hash.AddValue(Name);
        hash.AddValue(CreationTime);
        hash.AddValue(TerminationTime);
        hash.AddValue(Status);
        hash.AddValue(BuildId);
        hash.AddValue(BuildArn);
        hash.AddValue(ScriptId);
        hash.AddValue(ScriptArn);
        hash.AddValue(ServerLaunchPath);
        hash.AddValue(ServerLaunchParameters);
        hash.AddValue(LogPaths);
        hash.AddValue(NewGameSessionProtectionPolicy);
        hash.AddValue(OperatingSystem);
        hash.AddValue(ResourceCreationLimitPolicy);
        hash.AddValue(MetricGroups);
        hash.AddValue(StoppedActions);
        hash.AddValue(InstanceRoleArn);
        hash.AddValue(CertificateConfiguration);
        hash.AddValue(ComputeType);
        hash.AddValue(AnywhereConfiguration);
        hash.AddValue(InstanceRoleCredentialsProvider);
        hash.AddValue(PlayerGatewayMode);
        hash.AddValue(PlayerGatewayConfiguration);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
