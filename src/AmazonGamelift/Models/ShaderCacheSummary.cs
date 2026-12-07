using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Extensions;
using AmazonGamelift.Core.Models;
using AmazonGamelift.Models.Enums;

namespace AmazonGamelift.Models;

public record ShaderCacheSummary
{
    /// <summary>
    /// A unique identifier for the shader cache, formatted as a 32-character hexadecimal string. Format is 1271e693c50b940e228582f1ccdd4e27.
    /// </summary>
    [JsonPropertyName("Identifier")]
    public required string Identifier
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// An Amazon Resource Name (ARN) that uniquely identifies the application resource. Example ARN: arn:aws:gameliftstreams:us-west-2:111122223333:application/a-9ZY8X7Wv6.
    /// </summary>
    [JsonPropertyName("ApplicationArn")]
    public required string ApplicationArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The current status of the shader cache. Possible statuses include the following: INITIALIZED: Amazon GameLift Streams received the request and is preparing the shader cache. PROCESSING: Amazon GameLift Streams is replicating the shader cache to the streaming locations in the associated stream groups. READY: The shader cache is replicated and available for use in stream sessions. DELETING: Amazon GameLift Streams is deleting the shader cache. ERROR: An error occurred during shader cache processing. Create a new shader cache to try again.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Status")]
    public StatusShaderCacheSummary? Status { get; init; }

    /// <summary>
    /// A timestamp that indicates when this resource was last updated. Timestamps are expressed using in ISO8601 format, such as: 2022-12-27T22:29:40+00:00 (UTC).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastUpdatedAt")]
    public string? LastUpdatedAt { get; init; }

    /// <summary>
    /// The total storage used by all compiled shader files in this shader cache, in bytes.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StorageBytes")]
    public int? StorageBytes { get; init; }

    /// <summary>
    /// The stream groups compatible with this shader cache. Compatibility is based on GPU type and GPU driver version. For more information on shader cache compatibility, see Shader caches in the Amazon GameLift Streams Developer Guide. This value is a set of Amazon Resource Names (ARNs) that uniquely identify stream group resources. Example ARN: arn:aws:gameliftstreams:us-west-2:111122223333:streamgroup/sg-1AB2C3De4.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AssociatedStreamGroups")]
    public IReadOnlyList<string>? AssociatedStreamGroups { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ShaderCacheSummary? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Identifier.ValueEquals(other.Identifier)
            && ApplicationArn.ValueEquals(other.ApplicationArn)
            && Status.ValueEquals(other.Status)
            && LastUpdatedAt.ValueEquals(other.LastUpdatedAt)
            && StorageBytes.ValueEquals(other.StorageBytes)
            && AssociatedStreamGroups.ValueEquals(other.AssociatedStreamGroups)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Identifier);
        hash.AddValue(ApplicationArn);
        hash.AddValue(Status);
        hash.AddValue(LastUpdatedAt);
        hash.AddValue(StorageBytes);
        hash.AddValue(AssociatedStreamGroups);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
