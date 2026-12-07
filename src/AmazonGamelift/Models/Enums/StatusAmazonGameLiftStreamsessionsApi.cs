using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

/// <summary>
/// The result of the ExportStreamSessionFiles operation.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusAmazonGameLiftStreamsessionsApi>))]
public sealed class StatusAmazonGameLiftStreamsessionsApi : OpenStringEnum<StatusAmazonGameLiftStreamsessionsApi>
{
    private StatusAmazonGameLiftStreamsessionsApi(string value) : base(value)
    {
    }

    public static readonly StatusAmazonGameLiftStreamsessionsApi Succeeded = new("SUCCEEDED");

    public static readonly StatusAmazonGameLiftStreamsessionsApi Failed = new("FAILED");

    public static readonly StatusAmazonGameLiftStreamsessionsApi Pending = new("PENDING");

    public TResult Match<TResult>(Func<TResult> onSucceeded,
        Func<TResult> onFailed,
        Func<TResult> onPending,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Succeeded => onSucceeded(),
            _ when this == Failed => onFailed(),
            _ when this == Pending => onPending(),
            _ => otherwise(Value)
        };

    public void Match(Action onSucceeded, Action onFailed, Action onPending, Action<string> otherwise)
    {
        if (this == Succeeded) onSucceeded();
        else if (this == Failed) onFailed();
        else if (this == Pending) onPending();
        else otherwise(Value);
    }
}
