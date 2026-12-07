using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Extensions;
using AmazonGamelift.Core.Models;

namespace AmazonGamelift.Models;

public record StreamgroupsStreamsessionsRequest
{
    /// <summary>
    /// A unique identifier that represents a client request. The request is idempotent, which ensures that an API request completes only once. When users send a request, Amazon GameLift Streams automatically populates this field.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClientToken")]
    public string? ClientToken { get; init; }

    /// <summary>
    /// A human-readable label for the stream session. You can update this value later.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    /// <summary>
    /// The data transport protocol to use for the stream session.
    /// </summary>
    [JsonPropertyName("Protocol")]
    public string Protocol { get; } = "WebRTC";

    /// <summary>
    /// A WebRTC ICE offer string to use when initializing a WebRTC connection. Typically, the offer is a very long JSON string. Provide the string as a text value in quotes. Amazon GameLift Streams also supports setting the field to "NO_CLIENT_CONNECTION". This will create a session without needing any browser request or Web SDK integration. The session starts up as usual and waits for a reconnection from a browser, which is accomplished using CreateStreamSessionConnection.
    /// </summary>
    [JsonPropertyName("SignalRequest")]
    public required string SignalRequest
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// An Amazon Resource Name (ARN) or ID that uniquely identifies the application resource. Example ARN: arn:aws:gameliftstreams:us-west-2:111122223333:application/a-9ZY8X7Wv6. Example ID: a-9ZY8X7Wv6.
    /// </summary>
    [JsonPropertyName("ApplicationIdentifier")]
    public required string ApplicationIdentifier
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// An opaque, unique identifier for an end-user, defined by the developer.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UserId")]
    public string? UserId { get; init; }

    /// <summary>
    /// A list of locations, in order of priority, where you want Amazon GameLift Streams to start a stream from. For example, us-east-1. Amazon GameLift Streams selects the location with the next available capacity to start a single stream session in. If this value is empty, Amazon GameLift Streams attempts to start a stream session in the primary location. For a complete list of locations that Amazon GameLift Streams supports, refer to Regions, quotas, and limitations in the Amazon GameLift Streams Developer Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Locations")]
    public IReadOnlyList<string>? Locations { get; init; }

    /// <summary>
    /// Length of time (in seconds) that Amazon GameLift Streams should wait for a client to connect or reconnect to the stream session. Applies to both connection and reconnection scenarios. This time span starts when the stream session reaches ACTIVE state. If no client connects before the timeout, Amazon GameLift Streams terminates the stream session. Default value is 120.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ConnectionTimeoutSeconds")]
    public int? ConnectionTimeoutSeconds { get; init; }

    /// <summary>
    /// The maximum duration of a session. Amazon GameLift Streams will automatically terminate a session after this amount of time has elapsed, regardless of any existing client connections. Default value is 43200 (12 hours).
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
    /// The ARN of an AWS Identity and Access Management (IAM) role that Amazon GameLift Streams assumes on your behalf during the stream session. The role grants Amazon GameLift Streams permission to obtain temporary credentials for your application. The role's trust policy must allow the gameliftstreams.amazonaws.com service principal to assume it. The role name must start with GameLiftStreams-.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RoleArn")]
    public string? RoleArn { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DisplayConfiguration")]
    public DisplayConfiguration? DisplayConfiguration { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(StreamgroupsStreamsessionsRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ClientToken.ValueEquals(other.ClientToken)
            && Description.ValueEquals(other.Description)
            && Protocol.ValueEquals(other.Protocol)
            && SignalRequest.ValueEquals(other.SignalRequest)
            && ApplicationIdentifier.ValueEquals(other.ApplicationIdentifier)
            && UserId.ValueEquals(other.UserId)
            && Locations.ValueEquals(other.Locations)
            && ConnectionTimeoutSeconds.ValueEquals(other.ConnectionTimeoutSeconds)
            && SessionLengthSeconds.ValueEquals(other.SessionLengthSeconds)
            && AdditionalLaunchArgs.ValueEquals(other.AdditionalLaunchArgs)
            && AdditionalEnvironmentVariables.ValueEquals(other.AdditionalEnvironmentVariables)
            && PerformanceStatsConfiguration.ValueEquals(other.PerformanceStatsConfiguration)
            && RoleArn.ValueEquals(other.RoleArn)
            && DisplayConfiguration.ValueEquals(other.DisplayConfiguration)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ClientToken);
        hash.AddValue(Description);
        hash.AddValue(Protocol);
        hash.AddValue(SignalRequest);
        hash.AddValue(ApplicationIdentifier);
        hash.AddValue(UserId);
        hash.AddValue(Locations);
        hash.AddValue(ConnectionTimeoutSeconds);
        hash.AddValue(SessionLengthSeconds);
        hash.AddValue(AdditionalLaunchArgs);
        hash.AddValue(AdditionalEnvironmentVariables);
        hash.AddValue(PerformanceStatsConfiguration);
        hash.AddValue(RoleArn);
        hash.AddValue(DisplayConfiguration);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
