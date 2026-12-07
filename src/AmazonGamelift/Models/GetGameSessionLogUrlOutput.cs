using System.Text.Json.Serialization;
using AmazonGamelift.Core.Models;

namespace AmazonGamelift.Models;

public record GetGameSessionLogUrlOutput
{
    /// <summary>
    /// Location of the requested game session logs, available for download. This URL is valid for 15 minutes, after which S3 will reject any download request using this URL. You can request a new URL any time within the 14-day period that the logs are retained.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PreSignedUrl")]
    public string? PreSignedUrl { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
