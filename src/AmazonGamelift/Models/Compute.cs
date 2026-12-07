using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Extensions;
using AmazonGamelift.Core.Models;
using AmazonGamelift.Models.Enums;

namespace AmazonGamelift.Models;

public record Compute
{
    /// <summary>
    /// A unique identifier for the fleet that the compute belongs to.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FleetId")]
    public string? FleetId { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the fleet that the compute belongs to.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FleetArn")]
    public string? FleetArn { get; init; }

    /// <summary>
    /// A descriptive label for the compute resource. For instances in a managed EC2 fleet, the compute name is the same value as the InstanceId ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ComputeName")]
    public string? ComputeName { get; init; }

    /// <summary>
    /// The ARN that is assigned to a compute resource and uniquely identifies it. ARNs are unique across locations. Instances in managed EC2 fleets are not assigned a Compute ARN.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ComputeArn")]
    public string? ComputeArn { get; init; }

    /// <summary>
    /// The IP address of a compute resource. Amazon GameLift Servers requires a DNS name or IP address for a compute.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IpAddress")]
    public string? IpAddress { get; init; }

    /// <summary>
    /// The DNS name of a compute resource. Amazon GameLift Servers requires a DNS name or IP address for a compute.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DnsName")]
    public string? DnsName { get; init; }

    /// <summary>
    /// Current status of the compute. A compute must have an ACTIVE status to host game sessions. Valid values include PENDING, ACTIVE, TERMINATING, and IMPAIRED. While the ComputeStatus enum type is valid for Container based servers, the result may also include other non-enumerated string values such as "Active" for fleets which are not Container-based.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ComputeStatus")]
    public ComputeStatus? ComputeStatus { get; init; }

    /// <summary>
    /// The name of the custom location you added to the fleet that this compute resource resides in.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Location")]
    public string? Location { get; init; }

    /// <summary>
    /// A time stamp indicating when this data object was created. Format is a number expressed in Unix time as milliseconds (for example "1469498468.057").
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreationTime")]
    public DateTimeOffset? CreationTime { get; init; }

    /// <summary>
    /// The type of operating system on the compute resource. Amazon Linux 2 (AL2) will reach end of support on 6/30/2026. See more details in the Amazon Linux 2 FAQs. For game servers that are hosted on AL2 and use server SDK version 4.x for Amazon GameLift Servers, first update the game server build to server SDK 5.x, and then deploy to AL2023 instances. See Migrate to server SDK version 5.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OperatingSystem")]
    public OperatingSystemCompute? OperatingSystem { get; init; }

    /// <summary>
    /// The Amazon EC2 instance type that the fleet uses. For registered computes in an Amazon GameLift Servers Anywhere fleet, this property is empty.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Type")]
    public TypeCompute? Type { get; init; }

    /// <summary>
    /// The Amazon GameLift Servers SDK endpoint connection for a registered compute resource in an Anywhere fleet. The game servers on the compute use this endpoint to connect to the Amazon GameLift Servers service.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GameLiftServiceSdkEndpoint")]
    public string? GameLiftServiceSdkEndpoint { get; init; }

    /// <summary>
    /// The endpoint of the Amazon GameLift Servers Agent.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GameLiftAgentEndpoint")]
    public string? GameLiftAgentEndpoint { get; init; }

    /// <summary>
    /// The InstanceID of the EC2 instance that is hosting the compute.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstanceId")]
    public string? InstanceId { get; init; }

    /// <summary>
    /// A set of attributes for each container in the compute.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ContainerAttributes")]
    public IReadOnlyList<ContainerAttribute>? ContainerAttributes { get; init; }

    /// <summary>
    /// The game server container group definition for the compute.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GameServerContainerGroupDefinitionArn")]
    public string? GameServerContainerGroupDefinitionArn { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Compute? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return FleetId.ValueEquals(other.FleetId)
            && FleetArn.ValueEquals(other.FleetArn)
            && ComputeName.ValueEquals(other.ComputeName)
            && ComputeArn.ValueEquals(other.ComputeArn)
            && IpAddress.ValueEquals(other.IpAddress)
            && DnsName.ValueEquals(other.DnsName)
            && ComputeStatus.ValueEquals(other.ComputeStatus)
            && Location.ValueEquals(other.Location)
            && CreationTime.ValueEquals(other.CreationTime)
            && OperatingSystem.ValueEquals(other.OperatingSystem)
            && Type.ValueEquals(other.Type)
            && GameLiftServiceSdkEndpoint.ValueEquals(other.GameLiftServiceSdkEndpoint)
            && GameLiftAgentEndpoint.ValueEquals(other.GameLiftAgentEndpoint)
            && InstanceId.ValueEquals(other.InstanceId)
            && ContainerAttributes.ValueEquals(other.ContainerAttributes)
            && GameServerContainerGroupDefinitionArn.ValueEquals(other.GameServerContainerGroupDefinitionArn)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(FleetId);
        hash.AddValue(FleetArn);
        hash.AddValue(ComputeName);
        hash.AddValue(ComputeArn);
        hash.AddValue(IpAddress);
        hash.AddValue(DnsName);
        hash.AddValue(ComputeStatus);
        hash.AddValue(Location);
        hash.AddValue(CreationTime);
        hash.AddValue(OperatingSystem);
        hash.AddValue(Type);
        hash.AddValue(GameLiftServiceSdkEndpoint);
        hash.AddValue(GameLiftAgentEndpoint);
        hash.AddValue(InstanceId);
        hash.AddValue(ContainerAttributes);
        hash.AddValue(GameServerContainerGroupDefinitionArn);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
