using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

/// <summary>
/// The current status of the stream URL. Possible statuses include the following: ACTIVE: The stream URL is valid and can start stream sessions. EXPIRED: The stream URL has passed its expiration time and can no longer start stream sessions. REVOKED: The stream URL was revoked and can no longer start stream sessions. LIMIT_REACHED: The stream URL has been used the maximum number of times and can no longer start stream sessions.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusAmazonGameLiftStreamurlsApi>))]
public sealed class StatusAmazonGameLiftStreamurlsApi : OpenStringEnum<StatusAmazonGameLiftStreamurlsApi>
{
    private StatusAmazonGameLiftStreamurlsApi(string value) : base(value)
    {
    }

    public static readonly StatusAmazonGameLiftStreamurlsApi Active = new("ACTIVE");

    public static readonly StatusAmazonGameLiftStreamurlsApi Expired = new("EXPIRED");

    public static readonly StatusAmazonGameLiftStreamurlsApi Revoked = new("REVOKED");

    public static readonly StatusAmazonGameLiftStreamurlsApi LimitReached = new("LIMIT_REACHED");

    public TResult Match<TResult>(Func<TResult> onActive,
        Func<TResult> onExpired,
        Func<TResult> onRevoked,
        Func<TResult> onLimitReached,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Active => onActive(),
            _ when this == Expired => onExpired(),
            _ when this == Revoked => onRevoked(),
            _ when this == LimitReached => onLimitReached(),
            _ => otherwise(Value)
        };

    public void Match(Action onActive,
        Action onExpired,
        Action onRevoked,
        Action onLimitReached,
        Action<string> otherwise)
    {
        if (this == Active) onActive();
        else if (this == Expired) onExpired();
        else if (this == Revoked) onRevoked();
        else if (this == LimitReached) onLimitReached();
        else otherwise(Value);
    }
}
