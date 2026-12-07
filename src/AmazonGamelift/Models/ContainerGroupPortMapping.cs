using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Extensions;
using AmazonGamelift.Core.Models;

namespace AmazonGamelift.Models;

public record ContainerGroupPortMapping
{
    /// <summary>
    /// The name of the container, as defined in the container group definition.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ContainerName")]
    public string? ContainerName { get; init; }

    /// <summary>
    /// The runtime ID for the container that's running in a compute. This value is unique within the compute.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ContainerRuntimeId")]
    public string? ContainerRuntimeId { get; init; }

    /// <summary>
    /// A list of ContainerPortMapping objects that describe the port mappings for this container.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ContainerPortMappings")]
    public IReadOnlyList<ContainerPortMapping>? ContainerPortMappings { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ContainerGroupPortMapping? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ContainerName.ValueEquals(other.ContainerName)
            && ContainerRuntimeId.ValueEquals(other.ContainerRuntimeId)
            && ContainerPortMappings.ValueEquals(other.ContainerPortMappings)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ContainerName);
        hash.AddValue(ContainerRuntimeId);
        hash.AddValue(ContainerPortMappings);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
