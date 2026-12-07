using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

/// <summary>
/// Additional information about why the stream URL is in its current status. Amazon GameLift Streams populates this value when the status is REVOKED. Possible values include the following: userRevoked: You revoked the stream URL. revokedAndTerminatingSessions: You revoked the stream URL and Amazon GameLift Streams is ending its running stream sessions. revokedAndSessionsTerminated: You revoked the stream URL and its running stream sessions have ended. streamGroupDeleted: The stream group was deleted, which revoked the stream URL. applicationDeleted: The application was deleted, which revoked the
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusReasonAmazonGameLiftStreamurlsApi>))]
public sealed class StatusReasonAmazonGameLiftStreamurlsApi : OpenStringEnum<StatusReasonAmazonGameLiftStreamurlsApi>
{
    private StatusReasonAmazonGameLiftStreamurlsApi(string value) : base(value)
    {
    }

    public static readonly StatusReasonAmazonGameLiftStreamurlsApi UserRevoked = new("userRevoked");

    public static readonly StatusReasonAmazonGameLiftStreamurlsApi RevokedAndTerminatingSessions = new(
        "revokedAndTerminatingSessions");

    public static readonly StatusReasonAmazonGameLiftStreamurlsApi RevokedAndSessionsTerminated = new(
        "revokedAndSessionsTerminated");

    public static readonly StatusReasonAmazonGameLiftStreamurlsApi StreamGroupDeleted = new("streamGroupDeleted");

    public static readonly StatusReasonAmazonGameLiftStreamurlsApi ApplicationDeleted = new("applicationDeleted");

    public TResult Match<TResult>(Func<TResult> onUserRevoked,
        Func<TResult> onRevokedAndTerminatingSessions,
        Func<TResult> onRevokedAndSessionsTerminated,
        Func<TResult> onStreamGroupDeleted,
        Func<TResult> onApplicationDeleted,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == UserRevoked => onUserRevoked(),
            _ when this == RevokedAndTerminatingSessions => onRevokedAndTerminatingSessions(),
            _ when this == RevokedAndSessionsTerminated => onRevokedAndSessionsTerminated(),
            _ when this == StreamGroupDeleted => onStreamGroupDeleted(),
            _ when this == ApplicationDeleted => onApplicationDeleted(),
            _ => otherwise(Value)
        };

    public void Match(Action onUserRevoked,
        Action onRevokedAndTerminatingSessions,
        Action onRevokedAndSessionsTerminated,
        Action onStreamGroupDeleted,
        Action onApplicationDeleted,
        Action<string> otherwise)
    {
        if (this == UserRevoked) onUserRevoked();
        else if (this == RevokedAndTerminatingSessions) onRevokedAndTerminatingSessions();
        else if (this == RevokedAndSessionsTerminated) onRevokedAndSessionsTerminated();
        else if (this == StreamGroupDeleted) onStreamGroupDeleted();
        else if (this == ApplicationDeleted) onApplicationDeleted();
        else otherwise(Value);
    }
}
