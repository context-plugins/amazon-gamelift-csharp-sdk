using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

/// <summary>
/// A short description of the reason the stream session is in ERROR status or TERMINATED status. ERROR status reasons: applicationLogS3DestinationError: Could not write the application log to the Amazon S3 bucket that is configured for the streaming application. Make sure the bucket still exists. internalError: An internal service error occurred. Start a new stream session to continue streaming. invalidSignalRequest: The WebRTC signal request that was sent is not valid. When starting or reconnecting to a stream session, use generateSignalRequest in the Amazon GameLift Streams Web SDK to generate
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusReasonAmazonGameLiftStreamsessionsApi>))]
public sealed class StatusReasonAmazonGameLiftStreamsessionsApi : OpenStringEnum<StatusReasonAmazonGameLiftStreamsessionsApi>
{
    private StatusReasonAmazonGameLiftStreamsessionsApi(string value) : base(value)
    {
    }

    public static readonly StatusReasonAmazonGameLiftStreamsessionsApi InternalError = new("internalError");

    public static readonly StatusReasonAmazonGameLiftStreamsessionsApi InvalidSignalRequest = new(
        "invalidSignalRequest");

    public static readonly StatusReasonAmazonGameLiftStreamsessionsApi PlacementTimeout = new("placementTimeout");

    public static readonly StatusReasonAmazonGameLiftStreamsessionsApi ApplicationLogS3DestinationError = new(
        "applicationLogS3DestinationError");

    public static readonly StatusReasonAmazonGameLiftStreamsessionsApi AssumeRoleFailed = new("assumeRoleFailed");

    public static readonly StatusReasonAmazonGameLiftStreamsessionsApi ApplicationExit = new("applicationExit");

    public static readonly StatusReasonAmazonGameLiftStreamsessionsApi ConnectionTimeout = new("connectionTimeout");

    public static readonly StatusReasonAmazonGameLiftStreamsessionsApi ReconnectionTimeout = new("reconnectionTimeout");

    public static readonly StatusReasonAmazonGameLiftStreamsessionsApi MaxSessionLengthTimeout = new(
        "maxSessionLengthTimeout");

    public static readonly StatusReasonAmazonGameLiftStreamsessionsApi IdleTimeout = new("idleTimeout");

    public static readonly StatusReasonAmazonGameLiftStreamsessionsApi ApiTerminated = new("apiTerminated");

    public TResult Match<TResult>(Func<TResult> onInternalError,
        Func<TResult> onInvalidSignalRequest,
        Func<TResult> onPlacementTimeout,
        Func<TResult> onApplicationLogS3DestinationError,
        Func<TResult> onAssumeRoleFailed,
        Func<TResult> onApplicationExit,
        Func<TResult> onConnectionTimeout,
        Func<TResult> onReconnectionTimeout,
        Func<TResult> onMaxSessionLengthTimeout,
        Func<TResult> onIdleTimeout,
        Func<TResult> onApiTerminated,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == InternalError => onInternalError(),
            _ when this == InvalidSignalRequest => onInvalidSignalRequest(),
            _ when this == PlacementTimeout => onPlacementTimeout(),
            _ when this == ApplicationLogS3DestinationError => onApplicationLogS3DestinationError(),
            _ when this == AssumeRoleFailed => onAssumeRoleFailed(),
            _ when this == ApplicationExit => onApplicationExit(),
            _ when this == ConnectionTimeout => onConnectionTimeout(),
            _ when this == ReconnectionTimeout => onReconnectionTimeout(),
            _ when this == MaxSessionLengthTimeout => onMaxSessionLengthTimeout(),
            _ when this == IdleTimeout => onIdleTimeout(),
            _ when this == ApiTerminated => onApiTerminated(),
            _ => otherwise(Value)
        };

    public void Match(Action onInternalError,
        Action onInvalidSignalRequest,
        Action onPlacementTimeout,
        Action onApplicationLogS3DestinationError,
        Action onAssumeRoleFailed,
        Action onApplicationExit,
        Action onConnectionTimeout,
        Action onReconnectionTimeout,
        Action onMaxSessionLengthTimeout,
        Action onIdleTimeout,
        Action onApiTerminated,
        Action<string> otherwise)
    {
        if (this == InternalError) onInternalError();
        else if (this == InvalidSignalRequest) onInvalidSignalRequest();
        else if (this == PlacementTimeout) onPlacementTimeout();
        else if (this == ApplicationLogS3DestinationError) onApplicationLogS3DestinationError();
        else if (this == AssumeRoleFailed) onAssumeRoleFailed();
        else if (this == ApplicationExit) onApplicationExit();
        else if (this == ConnectionTimeout) onConnectionTimeout();
        else if (this == ReconnectionTimeout) onReconnectionTimeout();
        else if (this == MaxSessionLengthTimeout) onMaxSessionLengthTimeout();
        else if (this == IdleTimeout) onIdleTimeout();
        else if (this == ApiTerminated) onApiTerminated();
        else otherwise(Value);
    }
}
