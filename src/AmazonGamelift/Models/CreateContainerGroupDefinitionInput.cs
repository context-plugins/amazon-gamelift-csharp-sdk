using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Extensions;
using AmazonGamelift.Core.Models;
using AmazonGamelift.Models.Enums;

namespace AmazonGamelift.Models;

public record CreateContainerGroupDefinitionInput
{
    /// <summary>
    /// A descriptive identifier for the container group definition. The name value must be unique in an Amazon Web Services Region.
    /// </summary>
    [JsonPropertyName("Name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The type of container group being defined. Container group type determines how Amazon GameLift Servers deploys the container group on each fleet instance. Default value: GAME_SERVER
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ContainerGroupType")]
    public ContainerGroupTypeCreateContainerGroupDefinitionInput? ContainerGroupType { get; init; }

    /// <summary>
    /// The maximum amount of memory (in MiB) to allocate to the container group. All containers in the group share this memory. If you specify memory limits for an individual container, the total value must be greater than any individual container's memory limit. Default value: 1024
    /// </summary>
    [JsonPropertyName("TotalMemoryLimitMebibytes")]
    public required int TotalMemoryLimitMebibytes { get; init; }

    /// <summary>
    /// The maximum amount of vCPU units to allocate to the container group (1 vCPU is equal to 1024 CPU units). All containers in the group share these resources. If you set vCPU reservations for individual containers, the total value must be equal to or greater than the sum of the Vcpu values for all containers in the group. This property is required for a per-instance container group. For a game server container group, Amazon GameLift Servers requires either a total vCPU limit or a Vcpu value for the game server container. If you set a total vCPU limit for a game server container group, Amazon Game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TotalVcpuLimit")]
    public double? TotalVcpuLimit { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GameServerContainerDefinition")]
    public GameServerContainerDefinitionInput? GameServerContainerDefinition { get; init; }

    /// <summary>
    /// One or more definition for support containers in this group. You can define a support container in any type of container group. You can pass in your container definitions as a JSON file.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SupportContainerDefinitions")]
    public IReadOnlyList<SupportContainerDefinitionInput>? SupportContainerDefinitions { get; init; }

    /// <summary>
    /// The platform that all containers in the group use. Containers in a group must run on the same operating system. Default value: AMAZON_LINUX_2023 Amazon Linux 2 (AL2) will reach end of support on 6/30/2026. See more details in the Amazon Linux 2 FAQs. For game servers that are hosted on AL2 and use server SDK version 4.x for Amazon GameLift Servers, first update the game server build to server SDK 5.x, and then deploy to AL2023 instances. See Migrate to server SDK version 5.
    /// </summary>
    [JsonPropertyName("OperatingSystem")]
    public string OperatingSystem { get; } = "AMAZON_LINUX_2023";

    /// <summary>
    /// A description for the initial version of this container group definition.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VersionDescription")]
    public string? VersionDescription { get; init; }

    /// <summary>
    /// A list of labels to assign to the container group definition resource. Tags are developer-defined key-value pairs. Tagging Amazon Web Services resources is useful for resource management, access management and cost allocation. For more information, see Tagging Amazon Web Services Resources in the Amazon Web Services General Reference.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CreateContainerGroupDefinitionInput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Name.ValueEquals(other.Name)
            && ContainerGroupType.ValueEquals(other.ContainerGroupType)
            && TotalMemoryLimitMebibytes.ValueEquals(other.TotalMemoryLimitMebibytes)
            && TotalVcpuLimit.ValueEquals(other.TotalVcpuLimit)
            && GameServerContainerDefinition.ValueEquals(other.GameServerContainerDefinition)
            && SupportContainerDefinitions.ValueEquals(other.SupportContainerDefinitions)
            && OperatingSystem.ValueEquals(other.OperatingSystem)
            && VersionDescription.ValueEquals(other.VersionDescription)
            && Tags.ValueEquals(other.Tags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Name);
        hash.AddValue(ContainerGroupType);
        hash.AddValue(TotalMemoryLimitMebibytes);
        hash.AddValue(TotalVcpuLimit);
        hash.AddValue(GameServerContainerDefinition);
        hash.AddValue(SupportContainerDefinitions);
        hash.AddValue(OperatingSystem);
        hash.AddValue(VersionDescription);
        hash.AddValue(Tags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
