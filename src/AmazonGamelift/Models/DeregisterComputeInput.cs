using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Models;

namespace AmazonGamelift.Models;

public record DeregisterComputeInput
{
    /// <summary>
    /// A unique identifier for the fleet the compute resource is currently registered to.
    /// </summary>
    [JsonPropertyName("FleetId")]
    public required string FleetId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The unique identifier of the compute resource to deregister. For an Anywhere fleet compute, use the registered compute name.
    /// </summary>
    [JsonPropertyName("ComputeName")]
    public required string ComputeName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
