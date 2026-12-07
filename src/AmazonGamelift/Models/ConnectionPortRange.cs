using System.Text.Json.Serialization;
using AmazonGamelift.Core.Models;

namespace AmazonGamelift.Models;

public record ConnectionPortRange
{
    /// <summary>
    /// Starting value for the port range.
    /// </summary>
    [JsonPropertyName("FromPort")]
    public required int FromPort { get; init; }

    /// <summary>
    /// Ending value for the port. Port numbers are end-inclusive. This value must be equal to or greater than FromPort.
    /// </summary>
    [JsonPropertyName("ToPort")]
    public required int ToPort { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
