using System.Text.Json.Serialization;
using AmazonGamelift.Core.Models;
using AmazonGamelift.Models.Enums;

namespace AmazonGamelift.Models;

public record Ec2InstanceLimit
{
    /// <summary>
    /// The name of an Amazon EC2 instance type. See Amazon Elastic Compute Cloud Instance Types for detailed descriptions.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EC2InstanceType")]
    public Ec2InstanceTypeEc2InstanceLimit? Ec2InstanceType { get; init; }

    /// <summary>
    /// The number of instances for the specified type and location that are currently being used by the Amazon Web Services account.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CurrentInstances")]
    public int? CurrentInstances { get; init; }

    /// <summary>
    /// The number of instances that is allowed for the specified instance type and location.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstanceLimit")]
    public int? InstanceLimit { get; init; }

    /// <summary>
    /// An Amazon Web Services Region code, such as us-west-2.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Location")]
    public string? Location { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
