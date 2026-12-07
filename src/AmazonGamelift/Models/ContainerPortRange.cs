using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Models;
using AmazonGamelift.Models.Enums;

namespace AmazonGamelift.Models;

public record ContainerPortRange
{
    /// <summary>
    /// A starting value for the range of allowed port numbers.
    /// </summary>
    [JsonPropertyName("FromPort")]
    public required int FromPort { get; init; }

    /// <summary>
    /// An ending value for the range of allowed port numbers. Port numbers are end-inclusive. This value must be equal to or greater than FromPort.
    /// </summary>
    [JsonPropertyName("ToPort")]
    public required int ToPort { get; init; }

    /// <summary>
    /// The network protocol that these ports support.
    /// </summary>
    [JsonPropertyName("Protocol")]
    public required ProtocolAmazonGameLiftContainerGroupDefinitionApi Protocol
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
