using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Models;
using AmazonGamelift.Models.Enums;

namespace AmazonGamelift.Models;

public record LogDeliveryDestination
{
    /// <summary>
    /// The type of Amazon Web Services resource that receives the game session placement insight logs. This value is required. Valid values are: CLOUDWATCH -- an Amazon CloudWatch Logs log group. S3 -- an Amazon S3 bucket. FIREHOSE -- an Amazon Data Firehose delivery stream.
    /// </summary>
    [JsonPropertyName("LogDestination")]
    public required LogDestination LogDestination
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the resource that receives the game session placement insight logs. This resource must match the type that you specify in LogDestination. This value is required for FIREHOSE destinations. For CLOUDWATCH and S3, you can omit this value; Amazon GameLift Servers then creates a destination resource of the specified type on your behalf.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DestinationArn")]
    public string? DestinationArn { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
