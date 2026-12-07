using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Extensions;
using AmazonGamelift.Core.Models;
using AmazonGamelift.Models.Enums;

namespace AmazonGamelift.Models;

public record UpdateApplicationOutput
{
    /// <summary>
    /// The Amazon Resource Name (ARN) that's assigned to an application resource and uniquely identifies it across all Amazon Web Services Regions. Format is arn:aws:gameliftstreams:[AWS Region]:[AWS account]:application/[resource ID].
    /// </summary>
    [JsonPropertyName("Arn")]
    public required string Arn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A human-readable label for the application. You can edit this value.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RuntimeEnvironment")]
    public RuntimeEnvironmentModel? RuntimeEnvironment { get; init; }

    /// <summary>
    /// The relative path and file name of the executable file that launches the content for streaming.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExecutablePath")]
    public string? ExecutablePath { get; init; }

    /// <summary>
    /// Locations of log files that your content generates during a stream session. Amazon GameLift Streams uploads log files to the Amazon S3 bucket that you specify in ApplicationLogOutputUri at the end of a stream session. To retrieve stored log files, call GetStreamSession and get the LogFileLocationUri.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ApplicationLogPaths")]
    public IReadOnlyList<string>? ApplicationLogPaths { get; init; }

    /// <summary>
    /// An Amazon S3 URI to a bucket where you would like Amazon GameLift Streams to save application logs. Required if you specify one or more ApplicationLogPaths.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ApplicationLogOutputUri")]
    public string? ApplicationLogOutputUri { get; init; }

    /// <summary>
    /// The original Amazon S3 location of uploaded stream content for the application.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ApplicationSourceUri")]
    public string? ApplicationSourceUri { get; init; }

    /// <summary>
    /// A unique ID value that is assigned to the resource when it's created. Format example: a-9ZY8X7Wv6.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Id")]
    public string? Id { get; init; }

    /// <summary>
    /// The current status of the application resource. Possible statuses include the following: INITIALIZED: Amazon GameLift Streams has received the request and is initiating the work flow to create an application. PROCESSING: The create application work flow is in process. Amazon GameLift Streams is copying the content and caching for future deployment in a stream group. READY: The application is ready to deploy in a stream group. ERROR: An error occurred when setting up the application. See StatusReason for more information. DELETING: Amazon GameLift Streams is in the process of deleting the appli
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Status")]
    public StatusVariantLtvzng? Status { get; init; }

    /// <summary>
    /// A short description of the status reason when the application is in ERROR status.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StatusReason")]
    public StatusReasonAmazonGameLiftApplicationsApi? StatusReason { get; init; }

    /// <summary>
    /// A set of replication statuses for each location.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReplicationStatuses")]
    public IReadOnlyList<ReplicationStatus>? ReplicationStatuses { get; init; }

    /// <summary>
    /// A timestamp that indicates when this resource was created. Timestamps are expressed using in ISO8601 format, such as: 2022-12-27T22:29:40+00:00 (UTC).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreatedAt")]
    public string? CreatedAt { get; init; }

    /// <summary>
    /// A timestamp that indicates when this resource was last updated. Timestamps are expressed using in ISO8601 format, such as: 2022-12-27T22:29:40+00:00 (UTC).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastUpdatedAt")]
    public string? LastUpdatedAt { get; init; }

    /// <summary>
    /// A set of stream groups that this application is associated with. You can use any of these stream groups to stream your application. This value is a set of Amazon Resource Names (ARNs) that uniquely identify stream group resources. Example ARN: arn:aws:gameliftstreams:us-west-2:111122223333:streamgroup/sg-1AB2C3De4.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AssociatedStreamGroups")]
    public IReadOnlyList<string>? AssociatedStreamGroups { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(UpdateApplicationOutput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Arn.ValueEquals(other.Arn)
            && Description.ValueEquals(other.Description)
            && RuntimeEnvironment.ValueEquals(other.RuntimeEnvironment)
            && ExecutablePath.ValueEquals(other.ExecutablePath)
            && ApplicationLogPaths.ValueEquals(other.ApplicationLogPaths)
            && ApplicationLogOutputUri.ValueEquals(other.ApplicationLogOutputUri)
            && ApplicationSourceUri.ValueEquals(other.ApplicationSourceUri)
            && Id.ValueEquals(other.Id)
            && Status.ValueEquals(other.Status)
            && StatusReason.ValueEquals(other.StatusReason)
            && ReplicationStatuses.ValueEquals(other.ReplicationStatuses)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && LastUpdatedAt.ValueEquals(other.LastUpdatedAt)
            && AssociatedStreamGroups.ValueEquals(other.AssociatedStreamGroups)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Arn);
        hash.AddValue(Description);
        hash.AddValue(RuntimeEnvironment);
        hash.AddValue(ExecutablePath);
        hash.AddValue(ApplicationLogPaths);
        hash.AddValue(ApplicationLogOutputUri);
        hash.AddValue(ApplicationSourceUri);
        hash.AddValue(Id);
        hash.AddValue(Status);
        hash.AddValue(StatusReason);
        hash.AddValue(ReplicationStatuses);
        hash.AddValue(CreatedAt);
        hash.AddValue(LastUpdatedAt);
        hash.AddValue(AssociatedStreamGroups);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
