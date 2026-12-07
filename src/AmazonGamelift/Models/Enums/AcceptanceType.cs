using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

/// <summary>
/// Player response to the proposed match.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AcceptanceType>))]
public sealed class AcceptanceType : OpenStringEnum<AcceptanceType>
{
    private AcceptanceType(string value) : base(value)
    {
    }

    public static readonly AcceptanceType Accept = new("ACCEPT");

    public static readonly AcceptanceType Reject = new("REJECT");

    public TResult Match<TResult>(Func<TResult> onAccept, Func<TResult> onReject, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Accept => onAccept(),
            _ when this == Reject => onReject(),
            _ => otherwise(Value)
        };

    public void Match(Action onAccept, Action onReject, Action<string> otherwise)
    {
        if (this == Accept) onAccept();
        else if (this == Reject) onReject();
        else otherwise(Value);
    }
}
