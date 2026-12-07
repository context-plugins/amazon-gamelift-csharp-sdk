using System.Text.Json.Serialization;
using AmazonGamelift.Core.Models;
using AmazonGamelift.Models.Enums;

namespace AmazonGamelift.Models;

public record LocationalDeployment
{
    /// <summary>
    /// The status of fleet deployment activity in the location. IN_PROGRESS -- The deployment is in progress in the location. This status covers validation as well as the replacement of the location's containers. IMPAIRED -- The deployment failed validation in the location, and the location kept the containers that failed validation so that you can inspect them. A location reaches this status when the deployment's impairment strategy is MAINTAIN. COMPLETE -- The deployment has completed successfully in the location. ROLLBACK_IN_PROGRESS -- The deployment failed and rollback has been initiated in the
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DeploymentStatus")]
    public DeploymentStatusLocationalDeployment? DeploymentStatus { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
