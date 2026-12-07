using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Extensions;
using AmazonGamelift.Core.Models;
using AmazonGamelift.Models.Enums;

namespace AmazonGamelift.Models;

public record ContainerGroupDefinitionAmazonGameLiftOperationsApi
{
    /// <summary>
    /// The Amazon Resource Name (ARN) that is assigned to an Amazon GameLift Servers ContainerGroupDefinition resource. It uniquely identifies the resource across all Amazon Web Services Regions. Format is arn:aws:gamelift:[region]::containergroupdefinition/[container group definition name]:[version].
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ContainerGroupDefinitionArn")]
    public string? ContainerGroupDefinitionArn { get; init; }

    /// <summary>
    /// A time stamp indicating when this data object was created. Format is a number expressed in Unix time as milliseconds (for example "1469498468.057").
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreationTime")]
    public DateTimeOffset? CreationTime { get; init; }

    /// <summary>
    /// The platform that all containers in the container group definition run on. Amazon Linux 2 (AL2) will reach end of support on 6/30/2026. See more details in the Amazon Linux 2 FAQs. For game servers that are hosted on AL2 and use server SDK version 4.x for Amazon GameLift Servers, first update the game server build to server SDK 5.x, and then deploy to AL2023 instances. See Migrate to server SDK version 5.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OperatingSystem")]
    public OperatingSystemAmazonGameLiftContainerGroupDefinitionApi? OperatingSystem { get; init; }

    /// <summary>
    /// A descriptive identifier for the container group definition. The name value is unique in an Amazon Web Services Region.
    /// </summary>
    [JsonPropertyName("Name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The type of container group. Container group type determines how Amazon GameLift Servers deploys the container group on each fleet instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ContainerGroupType")]
    public ContainerGroupType? ContainerGroupType { get; init; }

    /// <summary>
    /// The amount of memory (in MiB) on a fleet instance to allocate for the container group. All containers in the group share these resources. You can set a limit for each container definition in the group. If individual containers have limits, this total value must be greater than any individual container's memory limit.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TotalMemoryLimitMebibytes")]
    public int? TotalMemoryLimitMebibytes { get; init; }

    /// <summary>
    /// The amount of vCPU units on a fleet instance to allocate for the container group (1 vCPU is equal to 1024 CPU units). All containers in the group share these resources. You can set a vCPU reservation for each container definition in the group. If individual containers have reservations, this total value must be equal to or greater than the sum of the reservations for each container in the group. For a game server container group, if this property is set, Amazon GameLift Servers uses this value to calculate how many game server container groups fit on an instance. If this property isn't set, th
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TotalVcpuLimit")]
    public double? TotalVcpuLimit { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GameServerContainerDefinition")]
    public GameServerContainerDefinition? GameServerContainerDefinition { get; init; }

    /// <summary>
    /// The set of definitions for support containers in this group. A container group definition might have zero support container definitions. Support containers can be used in any type of container group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SupportContainerDefinitions")]
    public IReadOnlyList<SupportContainerDefinition>? SupportContainerDefinitions { get; init; }

    /// <summary>
    /// Indicates the version of a particular container group definition. This number is incremented automatically when you update a container group definition. You can view, update, or delete individual versions or the entire container group definition.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VersionNumber")]
    public int? VersionNumber { get; init; }

    /// <summary>
    /// An optional description that was provided for a container group definition update. Each version can have a unique description.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VersionDescription")]
    public string? VersionDescription { get; init; }

    /// <summary>
    /// Current status of the container group definition resource. Values include: COPYING -- Amazon GameLift Servers is in the process of making copies of all container images that are defined in the group. While in this state, the resource can't be used to create a container fleet. READY -- Amazon GameLift Servers has copied the registry images for all containers that are defined in the group. You can use a container group definition in this status to create a container fleet. FAILED -- Amazon GameLift Servers failed to create a valid container group definition resource. For more details on the caus
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Status")]
    public StatusContainerGroupDefinition? Status { get; init; }

    /// <summary>
    /// Additional information about a container group definition that's in FAILED status. Possible reasons include: An internal issue prevented Amazon GameLift Servers from creating the container group definition resource. Delete the failed resource and call CreateContainerGroupDefinition again. An access-denied message means that you don't have permissions to access the container image on ECR. See IAM permission examples for help setting up required IAM permissions for Amazon GameLift Servers. The ImageUri value for at least one of the containers in the container group definition was invalid or not
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StatusReason")]
    public string? StatusReason { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ContainerGroupDefinitionAmazonGameLiftOperationsApi? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ContainerGroupDefinitionArn.ValueEquals(other.ContainerGroupDefinitionArn)
            && CreationTime.ValueEquals(other.CreationTime)
            && OperatingSystem.ValueEquals(other.OperatingSystem)
            && Name.ValueEquals(other.Name)
            && ContainerGroupType.ValueEquals(other.ContainerGroupType)
            && TotalMemoryLimitMebibytes.ValueEquals(other.TotalMemoryLimitMebibytes)
            && TotalVcpuLimit.ValueEquals(other.TotalVcpuLimit)
            && GameServerContainerDefinition.ValueEquals(other.GameServerContainerDefinition)
            && SupportContainerDefinitions.ValueEquals(other.SupportContainerDefinitions)
            && VersionNumber.ValueEquals(other.VersionNumber)
            && VersionDescription.ValueEquals(other.VersionDescription)
            && Status.ValueEquals(other.Status)
            && StatusReason.ValueEquals(other.StatusReason)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ContainerGroupDefinitionArn);
        hash.AddValue(CreationTime);
        hash.AddValue(OperatingSystem);
        hash.AddValue(Name);
        hash.AddValue(ContainerGroupType);
        hash.AddValue(TotalMemoryLimitMebibytes);
        hash.AddValue(TotalVcpuLimit);
        hash.AddValue(GameServerContainerDefinition);
        hash.AddValue(SupportContainerDefinitions);
        hash.AddValue(VersionNumber);
        hash.AddValue(VersionDescription);
        hash.AddValue(Status);
        hash.AddValue(StatusReason);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
