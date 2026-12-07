using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Models;
using AmazonGamelift.Models.Enums;

namespace AmazonGamelift.Models;

public record ContainerDependency
{
    /// <summary>
    /// A descriptive label for the container definition that this container depends on.
    /// </summary>
    [JsonPropertyName("ContainerName")]
    public required string ContainerName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The condition that the dependency container must reach before the dependent container can start. Valid conditions include: START - The dependency container must have started. COMPLETE - The dependency container has run to completion (exits). Use this condition with nonessential containers, such as those that run a script and then exit. The dependency container can't be an essential container. SUCCESS - The dependency container has run to completion and exited with a zero status. The dependency container can't be an essential container. HEALTHY - The dependency container has passed its Docker h
    /// </summary>
    [JsonPropertyName("Condition")]
    public required Condition Condition
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
