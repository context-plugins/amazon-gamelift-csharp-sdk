using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Models;

namespace AmazonGamelift.Models;

public record DescribeFleetLocationUtilizationInput
{
    /// <summary>
    /// A unique identifier for the fleet to request location utilization for. You can use either the fleet ID or ARN value.
    /// </summary>
    [JsonPropertyName("FleetId")]
    public required string FleetId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The fleet location to retrieve utilization information for. Specify a location in the form of an Amazon Web Services Region code, such as us-west-2.
    /// </summary>
    [JsonPropertyName("Location")]
    public required string Location
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
