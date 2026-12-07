using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

/// <summary>
/// Current status of protection for the game session. NoProtection -- The game session can be terminated during a scale-down event. FullProtection -- If the game session is in an ACTIVE status, it cannot be terminated during a scale-down event.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ProtectionPolicy>))]
public sealed class ProtectionPolicy : OpenStringEnum<ProtectionPolicy>
{
    private ProtectionPolicy(string value) : base(value)
    {
    }

    public static readonly ProtectionPolicy NoProtection = new("NoProtection");

    public static readonly ProtectionPolicy FullProtection = new("FullProtection");

    public TResult Match<TResult>(Func<TResult> onNoProtection,
        Func<TResult> onFullProtection,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == NoProtection => onNoProtection(),
            _ when this == FullProtection => onFullProtection(),
            _ => otherwise(Value)
        };

    public void Match(Action onNoProtection, Action onFullProtection, Action<string> otherwise)
    {
        if (this == NoProtection) onNoProtection();
        else if (this == FullProtection) onFullProtection();
        else otherwise(Value);
    }
}
