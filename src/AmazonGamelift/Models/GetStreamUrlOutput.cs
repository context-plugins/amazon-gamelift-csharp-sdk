using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Extensions;
using AmazonGamelift.Core.Models;
using AmazonGamelift.Models.Enums;

namespace AmazonGamelift.Models;

public record GetStreamUrlOutput
{
    /// <summary>
    /// The Amazon Resource Name (ARN) that uniquely identifies the stream URL across all Amazon Web Services Regions. Format is arn:aws:gameliftstreams:[AWS Region]:[AWS account]:streamurl/[stream group resource ID]/[stream URL resource ID].
    /// </summary>
    [JsonPropertyName("Arn")]
    public required string Arn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The unique identifier for the stream URL resource, for example su-1AB2C3De4.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StreamUrlId")]
    public string? StreamUrlId { get; init; }

    /// <summary>
    /// The shareable stream URL. Distribute this URL to end users so that they can start and play a stream session in a hosted web player. Treat the stream URL as a secret. Anyone who has it can start a stream session until the stream URL expires, is revoked, or reaches its usage limit.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StreamUrl")]
    public string? StreamUrl { get; init; }

    /// <summary>
    /// The current status of the stream URL. Possible statuses include the following: ACTIVE: The stream URL is valid and can start stream sessions. EXPIRED: The stream URL has passed its expiration time and can no longer start stream sessions. REVOKED: The stream URL was revoked and can no longer start stream sessions. LIMIT_REACHED: The stream URL has been used the maximum number of times and can no longer start stream sessions.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Status")]
    public StatusAmazonGameLiftStreamurlsApi? Status { get; init; }

    /// <summary>
    /// Additional information about why the stream URL is in its current status. Amazon GameLift Streams populates this value when the status is REVOKED. Possible values include the following: userRevoked: You revoked the stream URL. revokedAndTerminatingSessions: You revoked the stream URL and Amazon GameLift Streams is ending its running stream sessions. revokedAndSessionsTerminated: You revoked the stream URL and its running stream sessions have ended. streamGroupDeleted: The stream group was deleted, which revoked the stream URL. applicationDeleted: The application was deleted, which revoked the
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StatusReason")]
    public StatusReasonAmazonGameLiftStreamurlsApi? StatusReason { get; init; }

    /// <summary>
    /// The date and time when the stream URL expires and stops accepting new stream sessions. Timestamps are expressed using in ISO8601 format, such as: 2022-12-27T22:29:40+00:00 (UTC).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExpiresAt")]
    public string? ExpiresAt { get; init; }

    /// <summary>
    /// A timestamp that indicates when this resource was created. Timestamps are expressed using in ISO8601 format, such as: 2022-12-27T22:29:40+00:00 (UTC).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreatedAt")]
    public string? CreatedAt { get; init; }

    /// <summary>
    /// The maximum number of times the stream URL can start a stream session.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UsageLimit")]
    public int? UsageLimit { get; init; }

    /// <summary>
    /// The number of times the stream URL can still be used to start a stream session.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RemainingUses")]
    public int? RemainingUses { get; init; }

    /// <summary>
    /// The stream group that runs the stream sessions. This value is an Amazon Resource Name (ARN) that uniquely identifies the stream group resource. Example ARN: arn:aws:gameliftstreams:us-west-2:111122223333:streamgroup/sg-1AB2C3De4.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StreamGroupArn")]
    public string? StreamGroupArn { get; init; }

    /// <summary>
    /// The application that runs in the stream sessions. This value is an Amazon Resource Name (ARN) that uniquely identifies the application resource. Example ARN: arn:aws:gameliftstreams:us-west-2:111122223333:application/a-9ZY8X7Wv6.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ApplicationArn")]
    public string? ApplicationArn { get; init; }

    /// <summary>
    /// The data transport protocol used for stream sessions started from this stream URL.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Protocol")]
    public ProtocolAmazonGameLiftStreamurlsApi? Protocol { get; init; }

    /// <summary>
    /// The list of locations, in order of preference, where Amazon GameLift Streams places the stream session. For a complete list of locations that Amazon GameLift Streams supports, refer to Regions, quotas, and limitations in the Amazon GameLift Streams Developer Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Locations")]
    public IReadOnlyList<string>? Locations { get; init; }

    /// <summary>
    /// The maximum length of time, in seconds, that a stream session started from this stream URL can run.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SessionLengthSeconds")]
    public int? SessionLengthSeconds { get; init; }

    /// <summary>
    /// The descriptive label for the stream URL.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    /// <summary>
    /// The command-line arguments passed to the application when a stream session starts.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AdditionalLaunchArgs")]
    public IReadOnlyList<string>? AdditionalLaunchArgs { get; init; }

    /// <summary>
    /// The environment variables made available to the application when a stream session starts.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AdditionalEnvironmentVariables")]
    public IReadOnlyDictionary<string, string>? AdditionalEnvironmentVariables
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the IAM role that Amazon GameLift Streams assumes during stream sessions started from this stream URL. For more information, see Provide AWS credentials to your streaming application in the Amazon GameLift Streams Developer Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RoleArn")]
    public string? RoleArn { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DisplayConfiguration")]
    public DisplayConfiguration? DisplayConfiguration { get; init; }

    /// <summary>
    /// A list of the stream sessions that have been started through this stream URL.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StreamSessions")]
    public IReadOnlyList<StreamSessionSummaryAmazonGameLiftStreamurlsApi>? StreamSessions { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GetStreamUrlOutput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Arn.ValueEquals(other.Arn)
            && StreamUrlId.ValueEquals(other.StreamUrlId)
            && StreamUrl.ValueEquals(other.StreamUrl)
            && Status.ValueEquals(other.Status)
            && StatusReason.ValueEquals(other.StatusReason)
            && ExpiresAt.ValueEquals(other.ExpiresAt)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && UsageLimit.ValueEquals(other.UsageLimit)
            && RemainingUses.ValueEquals(other.RemainingUses)
            && StreamGroupArn.ValueEquals(other.StreamGroupArn)
            && ApplicationArn.ValueEquals(other.ApplicationArn)
            && Protocol.ValueEquals(other.Protocol)
            && Locations.ValueEquals(other.Locations)
            && SessionLengthSeconds.ValueEquals(other.SessionLengthSeconds)
            && Description.ValueEquals(other.Description)
            && AdditionalLaunchArgs.ValueEquals(other.AdditionalLaunchArgs)
            && AdditionalEnvironmentVariables.ValueEquals(other.AdditionalEnvironmentVariables)
            && RoleArn.ValueEquals(other.RoleArn)
            && DisplayConfiguration.ValueEquals(other.DisplayConfiguration)
            && StreamSessions.ValueEquals(other.StreamSessions)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Arn);
        hash.AddValue(StreamUrlId);
        hash.AddValue(StreamUrl);
        hash.AddValue(Status);
        hash.AddValue(StatusReason);
        hash.AddValue(ExpiresAt);
        hash.AddValue(CreatedAt);
        hash.AddValue(UsageLimit);
        hash.AddValue(RemainingUses);
        hash.AddValue(StreamGroupArn);
        hash.AddValue(ApplicationArn);
        hash.AddValue(Protocol);
        hash.AddValue(Locations);
        hash.AddValue(SessionLengthSeconds);
        hash.AddValue(Description);
        hash.AddValue(AdditionalLaunchArgs);
        hash.AddValue(AdditionalEnvironmentVariables);
        hash.AddValue(RoleArn);
        hash.AddValue(DisplayConfiguration);
        hash.AddValue(StreamSessions);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
