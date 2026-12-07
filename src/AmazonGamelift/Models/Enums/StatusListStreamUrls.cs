using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<StatusListStreamUrls>))]
public sealed class StatusListStreamUrls : OpenStringEnum<StatusListStreamUrls>
{
    private StatusListStreamUrls(string value) : base(value)
    {
    }

    public static readonly StatusListStreamUrls Active = new("ACTIVE");

    public static readonly StatusListStreamUrls Expired = new("EXPIRED");

    public static readonly StatusListStreamUrls Revoked = new("REVOKED");

    public static readonly StatusListStreamUrls LimitReached = new("LIMIT_REACHED");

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
