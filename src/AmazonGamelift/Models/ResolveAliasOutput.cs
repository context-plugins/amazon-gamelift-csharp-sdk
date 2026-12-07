using System.Text.Json.Serialization;
using AmazonGamelift.Core.Models;

namespace AmazonGamelift.Models;

public record ResolveAliasOutput
{
    /// <summary>
    /// The fleet identifier that the alias is pointing to.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FleetId")]
    public string? FleetId { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) associated with the GameLift fleet resource that this alias points to.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FleetArn")]
    public string? FleetArn { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
