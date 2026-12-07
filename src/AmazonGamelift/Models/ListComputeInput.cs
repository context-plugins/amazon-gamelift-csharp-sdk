using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Models;
using AmazonGamelift.Models.Enums;

namespace AmazonGamelift.Models;

public record ListComputeInput
{
    /// <summary>
    /// A unique identifier for the fleet to retrieve compute resources for.
    /// </summary>
    [JsonPropertyName("FleetId")]
    public required string FleetId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of a location to retrieve compute resources for. For an Amazon GameLift Servers Anywhere fleet, use a custom location. For a managed fleet, provide a Amazon Web Services Region or Local Zone code (for example: us-west-2 or us-west-2-lax-1).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Location")]
    public string? Location { get; init; }

    /// <summary>
    /// For computes in a managed container fleet, the name of the deployed container group definition.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ContainerGroupDefinitionName")]
    public string? ContainerGroupDefinitionName { get; init; }

    /// <summary>
    /// The status of computes in a managed container fleet, based on the success of the latest update deployment. ACTIVE -- The compute is deployed with the correct container definitions. It is ready to process game servers and host game sessions. IMPAIRED -- An update deployment to the compute failed, and the compute is deployed with incorrect container definitions.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ComputeStatus")]
    public ComputeStatusListComputeInput? ComputeStatus { get; init; }

    /// <summary>
    /// The maximum number of results to return. Use this parameter with NextToken to get results as a set of sequential pages.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Limit")]
    public int? Limit { get; init; }

    /// <summary>
    /// A token that indicates the start of the next sequential page of results. Use the token that is returned with a previous call to this operation. To start at the beginning of the result set, do not specify a value.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NextToken")]
    public string? NextToken { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
