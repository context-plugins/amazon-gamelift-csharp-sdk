using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Extensions;
using AmazonGamelift.Core.Models;

namespace AmazonGamelift.Models;

public record SupportContainerDefinitionInput
{
    /// <summary>
    /// A string that uniquely identifies the container definition within a container group.
    /// </summary>
    [JsonPropertyName("ContainerName")]
    public required string ContainerName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Establishes dependencies between this container and the status of other containers in the same container group. A container can have dependencies on multiple different containers. You can use dependencies to establish a startup/shutdown sequence across the container group. For example, you might specify that ContainerB has a START dependency on ContainerA. This dependency means that ContainerB can't start until after ContainerA has started. This dependency is reversed on shutdown, which means that ContainerB must shut down before ContainerA can shut down.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DependsOn")]
    public IReadOnlyList<ContainerDependency>? DependsOn { get; init; }

    /// <summary>
    /// A mount point that binds a path inside the container to a file or directory on the host system and lets it access the file or directory.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MountPoints")]
    public IReadOnlyList<ContainerMountPoint>? MountPoints { get; init; }

    /// <summary>
    /// A set of environment variables to pass to the container on startup. See the ContainerDefinition::environment parameter in the Amazon Elastic Container Service API Reference.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EnvironmentOverride")]
    public IReadOnlyList<ContainerEnvironment>? EnvironmentOverride { get; init; }

    /// <summary>
    /// Flags the container as vital for the container group to function properly. If an essential container fails, the entire container group restarts. At least one support container in a per-instance container group must be essential. When flagging a container as essential, also configure a health check so that the container can signal that it's healthy.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Essential")]
    public bool? Essential { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HealthCheck")]
    public ContainerHealthCheck? HealthCheck { get; init; }

    /// <summary>
    /// The location of the container image to deploy to a container fleet. Provide an image in an Amazon Elastic Container Registry public or private repository. The repository must be in the same Amazon Web Services account and Amazon Web Services Region where you're creating the container group definition. For limits on image size, see Amazon GameLift Servers endpoints and quotas. You can use any of the following image URI formats: Image ID only: [AWS account].dkr.ecr.[AWS region].amazonaws.com/[repository ID] Image ID and digest: [AWS account].dkr.ecr.[AWS region].amazonaws.com/[repository ID]@[di
    /// </summary>
    [JsonPropertyName("ImageUri")]
    public required string ImageUri
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A specified amount of memory (in MiB) to reserve for this container. If you don't specify a container-specific memory limit, the container shares the container group's total memory allocation. Related data type: ContainerGroupDefinition TotalMemoryLimitMebibytes
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MemoryHardLimitMebibytes")]
    public int? MemoryHardLimitMebibytes { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PortConfiguration")]
    public ContainerPortConfiguration? PortConfiguration { get; init; }

    /// <summary>
    /// The number of vCPU units to reserve for this container. The container can use more resources when needed, if available. If you don't reserve vCPU units for this container, it shares the container group's total vCPU limit. Related data type: ContainerGroupDefinition TotalVcpuLimit
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Vcpu")]
    public double? Vcpu { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LinuxCapabilities")]
    public LinuxCapabilities? LinuxCapabilities { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(SupportContainerDefinitionInput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ContainerName.ValueEquals(other.ContainerName)
            && DependsOn.ValueEquals(other.DependsOn)
            && MountPoints.ValueEquals(other.MountPoints)
            && EnvironmentOverride.ValueEquals(other.EnvironmentOverride)
            && Essential.ValueEquals(other.Essential)
            && HealthCheck.ValueEquals(other.HealthCheck)
            && ImageUri.ValueEquals(other.ImageUri)
            && MemoryHardLimitMebibytes.ValueEquals(other.MemoryHardLimitMebibytes)
            && PortConfiguration.ValueEquals(other.PortConfiguration)
            && Vcpu.ValueEquals(other.Vcpu)
            && LinuxCapabilities.ValueEquals(other.LinuxCapabilities)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ContainerName);
        hash.AddValue(DependsOn);
        hash.AddValue(MountPoints);
        hash.AddValue(EnvironmentOverride);
        hash.AddValue(Essential);
        hash.AddValue(HealthCheck);
        hash.AddValue(ImageUri);
        hash.AddValue(MemoryHardLimitMebibytes);
        hash.AddValue(PortConfiguration);
        hash.AddValue(Vcpu);
        hash.AddValue(LinuxCapabilities);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
