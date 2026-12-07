using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Models;
using AmazonGamelift.Models.Enums;

namespace AmazonGamelift.Models;

public record FleetDeployment
{
    /// <summary>
    /// A unique identifier for the deployment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DeploymentId")]
    public string? DeploymentId { get; init; }

    /// <summary>
    /// A unique identifier for the container fleet.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FleetId")]
    public string? FleetId { get; init; }

    /// <summary>
    /// The unique identifier for the version of the game server container group definition that is being deployed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GameServerBinaryArn")]
    public string? GameServerBinaryArn { get; init; }

    /// <summary>
    /// The unique identifier for the version of the game server container group definition to roll back to if deployment fails. Amazon GameLift Servers sets this property to the container group definition version that the fleet used when it was last active.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RollbackGameServerBinaryArn")]
    public string? RollbackGameServerBinaryArn { get; init; }

    /// <summary>
    /// The unique identifier for the version of the per-instance container group definition that is being deployed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PerInstanceBinaryArn")]
    public string? PerInstanceBinaryArn { get; init; }

    /// <summary>
    /// The unique identifier for the version of the per-instance container group definition to roll back to if deployment fails. Amazon GameLift Servers sets this property to the container group definition version that the fleet used when it was last active.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RollbackPerInstanceBinaryArn")]
    public string? RollbackPerInstanceBinaryArn { get; init; }

    /// <summary>
    /// The status of the fleet deployment. For per-location status, see LocationalDeployment. PENDING -- Amazon GameLift Servers has accepted the deployment and hasn't started it yet. IN_PROGRESS -- The deployment is in progress. This status covers validation as well as the replacement of the fleet's containers. IMPAIRED -- The deployment failed validation, and the fleet kept the containers that failed validation so that you can inspect them. A deployment reaches this status when its impairment strategy is MAINTAIN. COMPLETE -- The deployment has completed successfully in every fleet location. ROLLBA
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DeploymentStatus")]
    public DeploymentStatus? DeploymentStatus { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DeploymentConfiguration")]
    public DeploymentConfiguration? DeploymentConfiguration { get; init; }

    /// <summary>
    /// A time stamp indicating when this data object was created. Format is a number expressed in Unix time as milliseconds (for example "1469498468.057").
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreationTime")]
    public DateTimeOffset? CreationTime { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
