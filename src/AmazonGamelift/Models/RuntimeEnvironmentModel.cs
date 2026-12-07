using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Models;
using AmazonGamelift.Models.Enums;

namespace AmazonGamelift.Models;

public record RuntimeEnvironmentModel
{
    /// <summary>
    /// The operating system and other drivers. For Proton, this also includes the Proton compatibility layer.
    /// </summary>
    [JsonPropertyName("Type")]
    public required TypeAmazonGameLiftApplicationsApi Type
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Versioned container environment for the application operating system.
    /// </summary>
    [JsonPropertyName("Version")]
    public required string Version
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
