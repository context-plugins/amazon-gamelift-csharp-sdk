using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Extensions;
using AmazonGamelift.Core.Models;

namespace AmazonGamelift.Models;

public record SupportContainerDefinition
{
    /// <summary>
    /// The container definition identifier. Container names are unique within a container group definition.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ContainerName")]
    public string? ContainerName { get; init; }

    /// <summary>
    /// Indicates that the container relies on the status of other containers in the same container group during its startup and shutdown sequences. A container might have dependencies on multiple containers.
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
    /// A set of environment variables that's passed to the container on startup. See the ContainerDefinition::environment parameter in the Amazon Elastic Container Service API Reference.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EnvironmentOverride")]
    public IReadOnlyList<ContainerEnvironment>? EnvironmentOverride { get; init; }

    /// <summary>
    /// Indicates whether the container is vital to the container group. If an essential container fails, the entire container group restarts.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Essential")]
    public bool? Essential { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HealthCheck")]
    public ContainerHealthCheck? HealthCheck { get; init; }

    /// <summary>
    /// The URI to the image that Amazon GameLift Servers deploys to a container fleet. For a more specific identifier, see ResolvedImageDigest.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ImageUri")]
    public string? ImageUri { get; init; }

    /// <summary>
    /// The amount of memory that Amazon GameLift Servers makes available to the container. If memory limits aren't set for an individual container, the container shares the container group's total memory allocation. Related data type: ContainerGroupDefinition TotalMemoryLimitMebibytes
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MemoryHardLimitMebibytes")]
    public int? MemoryHardLimitMebibytes { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PortConfiguration")]
    public ContainerPortConfiguration? PortConfiguration { get; init; }

    /// <summary>
    /// A unique and immutable identifier for the container image. The digest is a SHA 256 hash of the container image manifest.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ResolvedImageDigest")]
    public string? ResolvedImageDigest { get; init; }

    /// <summary>
    /// The number of vCPU units that are reserved for the container. If no resources are reserved, the container shares the total vCPU limit for the container group. Related data type: ContainerGroupDefinition TotalVcpuLimit
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Vcpu")]
    public double? Vcpu { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LinuxCapabilities")]
    public LinuxCapabilities? LinuxCapabilities { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(SupportContainerDefinition? other)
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
            && ResolvedImageDigest.ValueEquals(other.ResolvedImageDigest)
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
        hash.AddValue(ResolvedImageDigest);
        hash.AddValue(Vcpu);
        hash.AddValue(LinuxCapabilities);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
