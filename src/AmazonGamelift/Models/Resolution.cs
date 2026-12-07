using System.Text.Json.Serialization;
using AmazonGamelift.Core.Models;

namespace AmazonGamelift.Models;

public record Resolution
{
    /// <summary>
    /// The width of the stream session's virtual monitor, in pixels. The value must be an even number.
    /// </summary>
    [JsonPropertyName("Width")]
    public required int Width { get; init; }

    /// <summary>
    /// The height of the stream session's virtual monitor, in pixels. The value must be an even number.
    /// </summary>
    [JsonPropertyName("Height")]
    public required int Height { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
