using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

/// <summary>
/// The type of access for the container.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AccessLevel>))]
public sealed class AccessLevel : OpenStringEnum<AccessLevel>
{
    private AccessLevel(string value) : base(value)
    {
    }

    public static readonly AccessLevel ReadOnly = new("READ_ONLY");

    public static readonly AccessLevel ReadAndWrite = new("READ_AND_WRITE");

    public TResult Match<TResult>(Func<TResult> onReadOnly,
        Func<TResult> onReadAndWrite,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ReadOnly => onReadOnly(),
            _ when this == ReadAndWrite => onReadAndWrite(),
            _ => otherwise(Value)
        };

    public void Match(Action onReadOnly, Action onReadAndWrite, Action<string> otherwise)
    {
        if (this == ReadOnly) onReadOnly();
        else if (this == ReadAndWrite) onReadAndWrite();
        else otherwise(Value);
    }
}
