using System.Text.Json.Serialization;
using AmazonGamelift.Core.Models;

namespace AmazonGamelift.Models;

public record GetInstanceAccessOutput
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstanceAccess")]
    public InstanceAccess? InstanceAccess { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
