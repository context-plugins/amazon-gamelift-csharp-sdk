using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Extensions;
using AmazonGamelift.Core.Models;

namespace AmazonGamelift.Models;

public record GameServerContainerDefinition
{
    /// <summary>
    /// The container definition identifier. Container names are unique within a container group definition.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ContainerName")]
    public string? ContainerName { get; init; }

    /// <summary>
    /// Indicates that the container relies on the status of other containers in the same container group during startup and shutdown sequences. A container might have dependencies on multiple containers.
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
    /// The URI to the image that Amazon GameLift Servers uses when deploying this container to a container fleet. For a more specific identifier, see ResolvedImageDigest.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ImageUri")]
    public string? ImageUri { get; init; }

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
    /// The Amazon GameLift Servers server SDK version that the game server is integrated with. Only game servers using 5.2.0 or higher are compatible with container fleets.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ServerSdkVersion")]
    public string? ServerSdkVersion { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LinuxCapabilities")]
    public LinuxCapabilities? LinuxCapabilities { get; init; }

    /// <summary>
    /// The number of vCPU units reserved for the game server container. The container can use more vCPU when it's available, up to the container group's total vCPU limit if one is set. If the container group has a total vCPU limit and the request doesn't set this value, Amazon GameLift Servers calculates the game server container's vCPU as the total vCPU limit minus the sum of the vCPU units reserved for the group's support containers. A game server container group needs either a total vCPU limit or this value. If the container group doesn't have a total vCPU limit, the group's containers can use up
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Vcpu")]
    public double? Vcpu { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GameServerContainerDefinition? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ContainerName.ValueEquals(other.ContainerName)
            && DependsOn.ValueEquals(other.DependsOn)
            && MountPoints.ValueEquals(other.MountPoints)
            && EnvironmentOverride.ValueEquals(other.EnvironmentOverride)
            && ImageUri.ValueEquals(other.ImageUri)
            && PortConfiguration.ValueEquals(other.PortConfiguration)
            && ResolvedImageDigest.ValueEquals(other.ResolvedImageDigest)
            && ServerSdkVersion.ValueEquals(other.ServerSdkVersion)
            && LinuxCapabilities.ValueEquals(other.LinuxCapabilities)
            && Vcpu.ValueEquals(other.Vcpu)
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
        hash.AddValue(ImageUri);
        hash.AddValue(PortConfiguration);
        hash.AddValue(ResolvedImageDigest);
        hash.AddValue(ServerSdkVersion);
        hash.AddValue(LinuxCapabilities);
        hash.AddValue(Vcpu);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
