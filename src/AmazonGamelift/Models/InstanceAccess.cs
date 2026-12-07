using System.Text.Json.Serialization;
using AmazonGamelift.Core.Models;
using AmazonGamelift.Models.Enums;

namespace AmazonGamelift.Models;

public record InstanceAccess
{
    /// <summary>
    /// A unique identifier for the fleet containing the instance to be accessed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FleetId")]
    public string? FleetId { get; init; }

    /// <summary>
    /// A unique identifier for the instance to be accessed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstanceId")]
    public string? InstanceId { get; init; }

    /// <summary>
    /// IP address assigned to the instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IpAddress")]
    public string? IpAddress { get; init; }

    /// <summary>
    /// Operating system that is running on the instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OperatingSystem")]
    public OperatingSystemInstanceAccess? OperatingSystem { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Credentials")]
    public InstanceCredentials? Credentials { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
