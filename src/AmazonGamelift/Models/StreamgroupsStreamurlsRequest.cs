using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Extensions;
using AmazonGamelift.Core.Models;

namespace AmazonGamelift.Models;

public record StreamgroupsStreamurlsRequest
{
    /// <summary>
    /// An Amazon Resource Name (ARN) or ID that uniquely identifies the application resource. Example ARN: arn:aws:gameliftstreams:us-west-2:111122223333:application/a-9ZY8X7Wv6. Example ID: a-9ZY8X7Wv6. This application must be associated with the stream group.
    /// </summary>
    [JsonPropertyName("ApplicationIdentifier")]
    public required string ApplicationIdentifier
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The data transport protocol for the stream session. Amazon GameLift Streams supports WebRTC.
    /// </summary>
    [JsonPropertyName("Protocol")]
    public string Protocol { get; } = "WebRTC";

    /// <summary>
    /// The number of minutes after creation that the stream URL remains valid. After this period, the status of the stream URL changes to EXPIRED and it can no longer start stream sessions. The minimum is 1 minute. For the maximum, see Regions, quotas, and limitations in the Amazon GameLift Streams Developer Guide.
    /// </summary>
    [JsonPropertyName("UrlExpiresAfterMinutes")]
    public required int UrlExpiresAfterMinutes { get; init; }

    /// <summary>
    /// The maximum number of times the stream URL can start a stream session. Each successful use reduces the remaining uses by one. The minimum is 1, and the default is 1. For the maximum, see Regions, quotas, and limitations in the Amazon GameLift Streams Developer Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UsageLimit")]
    public int? UsageLimit { get; init; }

    /// <summary>
    /// A descriptive label for the stream URL.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    /// <summary>
    /// A list of locations, in order of preference, where Amazon GameLift Streams can place the stream session. Specify each location by its Amazon Web Services Region code, for example us-east-1. For a complete list of locations that Amazon GameLift Streams supports, refer to Regions, quotas, and limitations in the Amazon GameLift Streams Developer Guide.
    /// </summary>
    [JsonPropertyName("Locations")]
    public required IReadOnlyList<string> Locations
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The maximum length of time, in seconds, that a stream session started from this stream URL can run. Valid values are 1-86400 seconds (1 second to 24 hours). The default is 43200 seconds (12 hours).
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
    /// A unique, case-sensitive identifier that you provide to ensure this request is idempotent. If you retry a request with the same ClientToken, Amazon GameLift Streams returns the original response without performing the operation again.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClientToken")]
    public string? ClientToken { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(StreamgroupsStreamurlsRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ApplicationIdentifier.ValueEquals(other.ApplicationIdentifier)
            && Protocol.ValueEquals(other.Protocol)
            && UrlExpiresAfterMinutes.ValueEquals(other.UrlExpiresAfterMinutes)
            && UsageLimit.ValueEquals(other.UsageLimit)
            && Description.ValueEquals(other.Description)
            && Locations.ValueEquals(other.Locations)
            && SessionLengthSeconds.ValueEquals(other.SessionLengthSeconds)
            && AdditionalLaunchArgs.ValueEquals(other.AdditionalLaunchArgs)
            && AdditionalEnvironmentVariables.ValueEquals(other.AdditionalEnvironmentVariables)
            && RoleArn.ValueEquals(other.RoleArn)
            && DisplayConfiguration.ValueEquals(other.DisplayConfiguration)
            && ClientToken.ValueEquals(other.ClientToken)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ApplicationIdentifier);
        hash.AddValue(Protocol);
        hash.AddValue(UrlExpiresAfterMinutes);
        hash.AddValue(UsageLimit);
        hash.AddValue(Description);
        hash.AddValue(Locations);
        hash.AddValue(SessionLengthSeconds);
        hash.AddValue(AdditionalLaunchArgs);
        hash.AddValue(AdditionalEnvironmentVariables);
        hash.AddValue(RoleArn);
        hash.AddValue(DisplayConfiguration);
        hash.AddValue(ClientToken);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
