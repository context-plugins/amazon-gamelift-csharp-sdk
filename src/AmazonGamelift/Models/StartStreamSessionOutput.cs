using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Extensions;
using AmazonGamelift.Core.Models;
using AmazonGamelift.Models.Enums;

namespace AmazonGamelift.Models;

public record StartStreamSessionOutput
{
    /// <summary>
    /// The Amazon Resource Name (ARN) that's assigned to a stream session resource. When combined with the stream group resource ID, this value uniquely identifies the stream session across all Amazon Web Services Regions. Format is arn:aws:gameliftstreams:[AWS Region]:[AWS account]:streamsession/[stream group resource ID]/[stream session resource ID].
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Arn")]
    public string? Arn { get; init; }

    /// <summary>
    /// A human-readable label for the stream session. You can update this value at any time.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    /// <summary>
    /// The unique identifier for the Amazon GameLift Streams stream group that is hosting the stream session. Format example: sg-1AB2C3De4.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StreamGroupId")]
    public string? StreamGroupId { get; init; }

    /// <summary>
    /// An opaque, unique identifier for an end-user, defined by the developer.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UserId")]
    public string? UserId { get; init; }

    /// <summary>
    /// The current status of the stream session. A stream session is ready for a client to connect when in ACTIVE status. ACTIVATING: The stream session is starting and preparing to stream. ACTIVE: The stream session is ready and waiting for a client connection. A client has ConnectionTimeoutSeconds (specified in StartStreamSession) from when the session reaches ACTIVE state to establish a connection. If no client connects within this timeframe, the session automatically terminates. CONNECTED: The stream session has a connected client. A session will automatically terminate if there is no user input
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Status")]
    public StatusActivating? Status { get; init; }

    /// <summary>
    /// A short description of the reason the stream session is in ERROR status or TERMINATED status. ERROR status reasons: applicationLogS3DestinationError: Could not write the application log to the Amazon S3 bucket that is configured for the streaming application. Make sure the bucket still exists. internalError: An internal service error occurred. Start a new stream session to continue streaming. invalidSignalRequest: The WebRTC signal request that was sent is not valid. When starting or reconnecting to a stream session, use generateSignalRequest in the Amazon GameLift Streams Web SDK to generate
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StatusReason")]
    public StatusReasonAmazonGameLiftStreamsessionsApi? StatusReason { get; init; }

    /// <summary>
    /// The data transfer protocol in use with the stream session.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Protocol")]
    public ProtocolAmazonGameLiftStreamsessionsApi? Protocol { get; init; }

    /// <summary>
    /// The location where Amazon GameLift Streams hosts and streams your application. For example, us-east-1. For a complete list of locations that Amazon GameLift Streams supports, refer to Regions, quotas, and limitations in the Amazon GameLift Streams Developer Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Location")]
    public string? Location { get; init; }

    /// <summary>
    /// The WebRTC ICE offer string that a client generates to initiate a connection to the stream session.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SignalRequest")]
    public string? SignalRequest { get; init; }

    /// <summary>
    /// The WebRTC answer string that the stream server generates in response to the SignalRequest.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SignalResponse")]
    public string? SignalResponse { get; init; }

    /// <summary>
    /// The length of time that Amazon GameLift Streams should wait for a client to connect or reconnect to the stream session. This time span starts when the stream session reaches ACTIVE or PENDING_CLIENT_RECONNECTION state. If no client connects (or reconnects) before the timeout, Amazon GameLift Streams terminates the stream session.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ConnectionTimeoutSeconds")]
    public int? ConnectionTimeoutSeconds { get; init; }

    /// <summary>
    /// The maximum duration of a session. Amazon GameLift Streams will automatically terminate a session after this amount of time has elapsed, regardless of any existing client connections.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SessionLengthSeconds")]
    public int? SessionLengthSeconds { get; init; }

    /// <summary>
    /// A list of CLI arguments that are sent to the streaming server when a stream session launches. You can use this to configure the application or stream session details. You can also provide custom arguments that Amazon GameLift Streams passes to your game client. AdditionalEnvironmentVariables and AdditionalLaunchArgs have similar purposes. AdditionalEnvironmentVariables passes data using environment variables; while AdditionalLaunchArgs passes data using command-line arguments.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AdditionalLaunchArgs")]
    public IReadOnlyList<string>? AdditionalLaunchArgs { get; init; }

    /// <summary>
    /// A set of options that you can use to control the stream session runtime environment, expressed as a set of key-value pairs. You can use this to configure the application or stream session details. You can also provide custom environment variables that Amazon GameLift Streams passes to your game client. If you want to debug your application with environment variables, we recommend that you do so in a local environment outside of Amazon GameLift Streams. For more information, refer to the Compatibility Guidance in the troubleshooting section of the Developer Guide. AdditionalEnvironmentVariables
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AdditionalEnvironmentVariables")]
    public IReadOnlyDictionary<string, string>? AdditionalEnvironmentVariables
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PerformanceStatsConfiguration")]
    public PerformanceStatsConfiguration? PerformanceStatsConfiguration { get; init; }

    /// <summary>
    /// Access location for log files that your content generates during a stream session. These log files are uploaded to cloud storage location at the end of a stream session. The Amazon GameLift Streams application resource defines which log files to upload.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LogFileLocationUri")]
    public string? LogFileLocationUri { get; init; }

    /// <summary>
    /// The URL of an S3 bucket that stores Amazon GameLift Streams WebSDK files. The URL is used to establish connection with the client.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("WebSdkProtocolUrl")]
    public string? WebSdkProtocolUrl { get; init; }

    /// <summary>
    /// A timestamp that indicates when this resource was last updated. Timestamps are expressed using in ISO8601 format, such as: 2022-12-27T22:29:40+00:00 (UTC).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastUpdatedAt")]
    public string? LastUpdatedAt { get; init; }

    /// <summary>
    /// A timestamp that indicates when this resource was created. Timestamps are expressed using in ISO8601 format, such as: 2022-12-27T22:29:40+00:00 (UTC).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreatedAt")]
    public string? CreatedAt { get; init; }

    /// <summary>
    /// The application streaming in this session. This value is an Amazon Resource Name (ARN) that uniquely identifies the application resource. Example ARN: arn:aws:gameliftstreams:us-west-2:111122223333:application/a-9ZY8X7Wv6.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ApplicationArn")]
    public string? ApplicationArn { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExportFilesMetadata")]
    public ExportFilesMetadata? ExportFilesMetadata { get; init; }

    /// <summary>
    /// The ARN of the AWS Identity and Access Management (IAM) role that Amazon GameLift Streams assumes on behalf of your application during the stream session.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RoleArn")]
    public string? RoleArn { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DisplayConfiguration")]
    public DisplayConfiguration? DisplayConfiguration { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(StartStreamSessionOutput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Arn.ValueEquals(other.Arn)
            && Description.ValueEquals(other.Description)
            && StreamGroupId.ValueEquals(other.StreamGroupId)
            && UserId.ValueEquals(other.UserId)
            && Status.ValueEquals(other.Status)
            && StatusReason.ValueEquals(other.StatusReason)
            && Protocol.ValueEquals(other.Protocol)
            && Location.ValueEquals(other.Location)
            && SignalRequest.ValueEquals(other.SignalRequest)
            && SignalResponse.ValueEquals(other.SignalResponse)
            && ConnectionTimeoutSeconds.ValueEquals(other.ConnectionTimeoutSeconds)
            && SessionLengthSeconds.ValueEquals(other.SessionLengthSeconds)
            && AdditionalLaunchArgs.ValueEquals(other.AdditionalLaunchArgs)
            && AdditionalEnvironmentVariables.ValueEquals(other.AdditionalEnvironmentVariables)
            && PerformanceStatsConfiguration.ValueEquals(other.PerformanceStatsConfiguration)
            && LogFileLocationUri.ValueEquals(other.LogFileLocationUri)
            && WebSdkProtocolUrl.ValueEquals(other.WebSdkProtocolUrl)
            && LastUpdatedAt.ValueEquals(other.LastUpdatedAt)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && ApplicationArn.ValueEquals(other.ApplicationArn)
            && ExportFilesMetadata.ValueEquals(other.ExportFilesMetadata)
            && RoleArn.ValueEquals(other.RoleArn)
            && DisplayConfiguration.ValueEquals(other.DisplayConfiguration)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Arn);
        hash.AddValue(Description);
        hash.AddValue(StreamGroupId);
        hash.AddValue(UserId);
        hash.AddValue(Status);
        hash.AddValue(StatusReason);
        hash.AddValue(Protocol);
        hash.AddValue(Location);
        hash.AddValue(SignalRequest);
        hash.AddValue(SignalResponse);
        hash.AddValue(ConnectionTimeoutSeconds);
        hash.AddValue(SessionLengthSeconds);
        hash.AddValue(AdditionalLaunchArgs);
        hash.AddValue(AdditionalEnvironmentVariables);
        hash.AddValue(PerformanceStatsConfiguration);
        hash.AddValue(LogFileLocationUri);
        hash.AddValue(WebSdkProtocolUrl);
        hash.AddValue(LastUpdatedAt);
        hash.AddValue(CreatedAt);
        hash.AddValue(ApplicationArn);
        hash.AddValue(ExportFilesMetadata);
        hash.AddValue(RoleArn);
        hash.AddValue(DisplayConfiguration);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
