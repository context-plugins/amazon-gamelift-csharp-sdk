using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Models;
using AmazonGamelift.Models.Enums;

namespace AmazonGamelift.Models;

public record ContainerMountPoint
{
    /// <summary>
    /// The path to the source file or directory.
    /// </summary>
    [JsonPropertyName("InstancePath")]
    public required string InstancePath
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The mount path on the container. If this property isn't set, the instance path is used.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ContainerPath")]
    public string? ContainerPath { get; init; }

    /// <summary>
    /// The type of access for the container.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AccessLevel")]
    public AccessLevel? AccessLevel { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
