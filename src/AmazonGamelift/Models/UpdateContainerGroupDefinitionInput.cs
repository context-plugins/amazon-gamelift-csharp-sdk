using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Extensions;
using AmazonGamelift.Core.Models;
using AmazonGamelift.Models.Enums;

namespace AmazonGamelift.Models;

public record UpdateContainerGroupDefinitionInput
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

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GameServerContainerDefinition")]
    public GameServerContainerDefinitionInput? GameServerContainerDefinition { get; init; }

    /// <summary>
    /// One or more definitions for support containers in this group. You can define a support container in any type of container group. You can pass in your container definitions as a JSON file.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SupportContainerDefinitions")]
    public IReadOnlyList<SupportContainerDefinitionInput>? SupportContainerDefinitions { get; init; }

    /// <summary>
    /// The maximum amount of memory (in MiB) to allocate to the container group. All containers in the group share this memory. If you specify memory limits for an individual container, the total value must be greater than any individual container's memory limit.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TotalMemoryLimitMebibytes")]
    public int? TotalMemoryLimitMebibytes { get; init; }

    /// <summary>
    /// The maximum amount of vCPU units to allocate to the container group (1 vCPU is equal to 1024 CPU units). All containers in the group share these resources. If you set vCPU reservations for individual containers, the total value must be equal to or greater than the sum of the Vcpu values for all containers in the group. For a game server container group, Amazon GameLift Servers requires either a total vCPU limit or a Vcpu value for the game server container. If the container group has a total vCPU limit, Amazon GameLift Servers uses this value to calculate how many game server container groups
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TotalVcpuLimit")]
    public double? TotalVcpuLimit { get; init; }

    /// <summary>
    /// A description for this update to the container group definition.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VersionDescription")]
    public string? VersionDescription { get; init; }

    /// <summary>
    /// The container group definition version to update. The new version starts with values from the source version, and then updates values included in this request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SourceVersionNumber")]
    public int? SourceVersionNumber { get; init; }

    /// <summary>
    /// The platform that all containers in the group use. Containers in a group must run on the same operating system. Amazon Linux 2 (AL2) will reach end of support on 6/30/2026. See more details in the Amazon Linux 2 FAQs. For game servers that are hosted on AL2 and use server SDK version 4.x for Amazon GameLift Servers, first update the game server build to server SDK 5.x, and then deploy to AL2023 instances. See Migrate to server SDK version 5.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OperatingSystem")]
    public OperatingSystemUpdateContainerGroupDefinitionInput? OperatingSystem { get; init; }

    /// <summary>
    /// If set, this update removes the container group's total vCPU limit, and the group's containers can use up to the instance's available vCPU. You can't remove the total vCPU limit from a per-instance container group. A game server container group needs either a total vCPU limit or a Vcpu value for the game server container. You can't set TotalVcpuLimit in the same request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RemoveAttributes")]
    public IReadOnlyList<RemoveAttributeAmazonGameLiftContainerGroupDefinitionApi>? RemoveAttributes { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(UpdateContainerGroupDefinitionInput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Name.ValueEquals(other.Name)
            && GameServerContainerDefinition.ValueEquals(other.GameServerContainerDefinition)
            && SupportContainerDefinitions.ValueEquals(other.SupportContainerDefinitions)
            && TotalMemoryLimitMebibytes.ValueEquals(other.TotalMemoryLimitMebibytes)
            && TotalVcpuLimit.ValueEquals(other.TotalVcpuLimit)
            && VersionDescription.ValueEquals(other.VersionDescription)
            && SourceVersionNumber.ValueEquals(other.SourceVersionNumber)
            && OperatingSystem.ValueEquals(other.OperatingSystem)
            && RemoveAttributes.ValueEquals(other.RemoveAttributes)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Name);
        hash.AddValue(GameServerContainerDefinition);
        hash.AddValue(SupportContainerDefinitions);
        hash.AddValue(TotalMemoryLimitMebibytes);
        hash.AddValue(TotalVcpuLimit);
        hash.AddValue(VersionDescription);
        hash.AddValue(SourceVersionNumber);
        hash.AddValue(OperatingSystem);
        hash.AddValue(RemoveAttributes);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
