using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Models;
using AmazonGamelift.Models.Enums;

namespace AmazonGamelift.Models;

public record IpPermission
{
    /// <summary>
    /// A starting value for a range of allowed port numbers. For fleets using Linux builds, only ports 22 and 1026-60000 are valid. For fleets using Windows builds, only ports 1026-60000 are valid.
    /// </summary>
    [JsonPropertyName("FromPort")]
    public required int FromPort { get; init; }

    /// <summary>
    /// An ending value for a range of allowed port numbers. Port numbers are end-inclusive. This value must be equal to or greater than FromPort. For fleets using Linux builds, only ports 22 and 1026-60000 are valid. For fleets using Windows builds, only ports 1026-60000 are valid.
    /// </summary>
    [JsonPropertyName("ToPort")]
    public required int ToPort { get; init; }

    /// <summary>
    /// A range of allowed IP addresses. This value must be expressed in CIDR notation. Example: "000.000.000.000/[subnet mask]" or optionally the shortened version "0.0.0.0/[subnet mask]".
    /// </summary>
    [JsonPropertyName("IpRange")]
    public required string IpRange
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The network communication protocol used by the fleet.
    /// </summary>
    [JsonPropertyName("Protocol")]
    public required Protocol Protocol
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
