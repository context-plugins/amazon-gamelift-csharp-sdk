using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Models;

namespace AmazonGamelift.Models;

public record ListTagsForResourceRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) that uniquely identifies the Amazon GameLift Servers resource that you want to retrieve tags for. Amazon GameLift Servers includes resource ARNs in the data object for the resource. You can retrieve the ARN by calling a List or Describe operation for the resource type.
    /// </summary>
    [JsonPropertyName("ResourceARN")]
    public required string ResourceArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
