using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Extensions;
using AmazonGamelift.Core.Models;

namespace AmazonGamelift.Models;

public record GameServerContainerDefinitionInput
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
    /// The location of the container image to deploy to a container fleet. Provide an image in an Amazon Elastic Container Registry public or private repository. The repository must be in the same Amazon Web Services account and Amazon Web Services Region where you're creating the container group definition. For limits on image size, see Amazon GameLift Servers endpoints and quotas. You can use any of the following image URI formats: Image ID only: [AWS account].dkr.ecr.[AWS region].amazonaws.com/[repository ID] Image ID and digest: [AWS account].dkr.ecr.[AWS region].amazonaws.com/[repository ID]@[di
    /// </summary>
    [JsonPropertyName("ImageUri")]
    public required string ImageUri
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("PortConfiguration")]
    public required ContainerPortConfiguration PortConfiguration
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon GameLift Servers server SDK version that the game server is integrated with. Only game servers using 5.2.0 or higher are compatible with container fleets.
    /// </summary>
    [JsonPropertyName("ServerSdkVersion")]
    public required string ServerSdkVersion
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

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

    public virtual bool Equals(GameServerContainerDefinitionInput? other)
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
        hash.AddValue(ServerSdkVersion);
        hash.AddValue(LinuxCapabilities);
        hash.AddValue(Vcpu);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
