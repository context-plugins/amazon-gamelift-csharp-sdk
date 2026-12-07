using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

/// <summary>
/// Controls what happens to running stream sessions when you revoke the stream URL. If you do not specify a value, the default is REVOKE_URL. Possible values include the following: REVOKE_URL: Stops the stream URL from starting new stream sessions. Running sessions continue until they end. REVOKE_AND_TERMINATE_SESSIONS: Stops new stream sessions and ends any running stream sessions.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<RevocationMode>))]
public sealed class RevocationMode : OpenStringEnum<RevocationMode>
{
    private RevocationMode(string value) : base(value)
    {
    }

    public static readonly RevocationMode RevokeUrl = new("REVOKE_URL");

    public static readonly RevocationMode RevokeAndTerminateSessions = new("REVOKE_AND_TERMINATE_SESSIONS");

    public TResult Match<TResult>(Func<TResult> onRevokeUrl,
        Func<TResult> onRevokeAndTerminateSessions,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == RevokeUrl => onRevokeUrl(),
            _ when this == RevokeAndTerminateSessions => onRevokeAndTerminateSessions(),
            _ => otherwise(Value)
        };

    public void Match(Action onRevokeUrl, Action onRevokeAndTerminateSessions, Action<string> otherwise)
    {
        if (this == RevokeUrl) onRevokeUrl();
        else if (this == RevokeAndTerminateSessions) onRevokeAndTerminateSessions();
        else otherwise(Value);
    }
}
