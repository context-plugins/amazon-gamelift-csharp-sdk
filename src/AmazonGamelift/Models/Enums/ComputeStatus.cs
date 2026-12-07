using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

/// <summary>
/// Current status of the compute. A compute must have an ACTIVE status to host game sessions. Valid values include PENDING, ACTIVE, TERMINATING, and IMPAIRED. While the ComputeStatus enum type is valid for Container based servers, the result may also include other non-enumerated string values such as "Active" for fleets which are not Container-based.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ComputeStatus>))]
public sealed class ComputeStatus : OpenStringEnum<ComputeStatus>
{
    private ComputeStatus(string value) : base(value)
    {
    }

    public static readonly ComputeStatus Pending = new("PENDING");

    public static readonly ComputeStatus Active = new("ACTIVE");

    public static readonly ComputeStatus Terminating = new("TERMINATING");

    public static readonly ComputeStatus Impaired = new("IMPAIRED");

    public TResult Match<TResult>(Func<TResult> onPending,
        Func<TResult> onActive,
        Func<TResult> onTerminating,
        Func<TResult> onImpaired,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Pending => onPending(),
            _ when this == Active => onActive(),
            _ when this == Terminating => onTerminating(),
            _ when this == Impaired => onImpaired(),
            _ => otherwise(Value)
        };

    public void Match(Action onPending,
        Action onActive,
        Action onTerminating,
        Action onImpaired,
        Action<string> otherwise)
    {
        if (this == Pending) onPending();
        else if (this == Active) onActive();
        else if (this == Terminating) onTerminating();
        else if (this == Impaired) onImpaired();
        else otherwise(Value);
    }
}
