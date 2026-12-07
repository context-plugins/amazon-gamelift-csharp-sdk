using System.Text.Json.Serialization;
using AmazonGamelift.Core.Models;

namespace AmazonGamelift.Models;

public record ContainerAttribute
{
    /// <summary>
    /// The identifier for a container that's running in a compute.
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

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
