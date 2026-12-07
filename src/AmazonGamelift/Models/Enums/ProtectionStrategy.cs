using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

/// <summary>
/// Determines how fleet deployment activity affects active game sessions on the fleet. A protected game session can't be terminated while it's active; a fleet sets the default protection for its new game sessions with NewGameSessionProtectionPolicy. WITH_PROTECTION -- The deployment honors game session protection, and delays actions that would interrupt a protected active game session until the game session ends. IGNORE_PROTECTION -- The deployment replaces containers regardless of game session activity, including active game sessions. This option is useful during development and testing. This se
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ProtectionStrategy>))]
public sealed class ProtectionStrategy : OpenStringEnum<ProtectionStrategy>
{
    private ProtectionStrategy(string value) : base(value)
    {
    }

    public static readonly ProtectionStrategy WithProtection = new("WITH_PROTECTION");

    public static readonly ProtectionStrategy IgnoreProtection = new("IGNORE_PROTECTION");

    public TResult Match<TResult>(Func<TResult> onWithProtection,
        Func<TResult> onIgnoreProtection,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == WithProtection => onWithProtection(),
            _ when this == IgnoreProtection => onIgnoreProtection(),
            _ => otherwise(Value)
        };

    public void Match(Action onWithProtection, Action onIgnoreProtection, Action<string> otherwise)
    {
        if (this == WithProtection) onWithProtection();
        else if (this == IgnoreProtection) onIgnoreProtection();
        else otherwise(Value);
    }
}
