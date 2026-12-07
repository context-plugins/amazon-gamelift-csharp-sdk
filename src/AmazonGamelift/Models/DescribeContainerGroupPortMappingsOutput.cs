using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Extensions;
using AmazonGamelift.Core.Models;
using AmazonGamelift.Models.Enums;

namespace AmazonGamelift.Models;

public record DescribeContainerGroupPortMappingsOutput
{
    /// <summary>
    /// A unique identifier for the container fleet.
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
    /// The location of the fleet instance, expressed as an Amazon Web Services Region code, such as us-west-2.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Location")]
    public string? Location { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) that is assigned to the container group definition. The ARN value also identifies the specific container group definition version in use.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ContainerGroupDefinitionArn")]
    public string? ContainerGroupDefinitionArn { get; init; }

    /// <summary>
    /// The type of container group that was specified in the request. Valid values are GAME_SERVER or PER_INSTANCE.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ContainerGroupType")]
    public ContainerGroupTypeDescribeContainerGroupPortMappingsOutput? ContainerGroupType { get; init; }

    /// <summary>
    /// A unique identifier for the compute resource running the game server container group. Returned when ContainerGroupType is GAME_SERVER.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ComputeName")]
    public string? ComputeName { get; init; }

    /// <summary>
    /// A unique identifier for the fleet instance. For GAME_SERVER requests, this is the instance running the specified compute. For PER_INSTANCE requests, this is the instance specified in the request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstanceId")]
    public string? InstanceId { get; init; }

    /// <summary>
    /// A list of ContainerGroupPortMapping objects that describe the port mappings for each container in the container group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ContainerGroupPortMappings")]
    public IReadOnlyList<ContainerGroupPortMapping>? ContainerGroupPortMappings { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DescribeContainerGroupPortMappingsOutput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return FleetId.ValueEquals(other.FleetId)
            && FleetArn.ValueEquals(other.FleetArn)
            && Location.ValueEquals(other.Location)
            && ContainerGroupDefinitionArn.ValueEquals(other.ContainerGroupDefinitionArn)
            && ContainerGroupType.ValueEquals(other.ContainerGroupType)
            && ComputeName.ValueEquals(other.ComputeName)
            && InstanceId.ValueEquals(other.InstanceId)
            && ContainerGroupPortMappings.ValueEquals(other.ContainerGroupPortMappings)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(FleetId);
        hash.AddValue(FleetArn);
        hash.AddValue(Location);
        hash.AddValue(ContainerGroupDefinitionArn);
        hash.AddValue(ContainerGroupType);
        hash.AddValue(ComputeName);
        hash.AddValue(InstanceId);
        hash.AddValue(ContainerGroupPortMappings);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
