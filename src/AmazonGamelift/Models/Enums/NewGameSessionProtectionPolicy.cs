using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

/// <summary>
/// The status of termination protection for active game sessions on the fleet. By default, this property is set to NoProtection. You can also set game session protection for an individual game session by calling UpdateGameSession. NoProtection - Game sessions can be terminated during active gameplay as a result of a scale-down event. FullProtection - Game sessions in ACTIVE status cannot be terminated during a scale-down event.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<NewGameSessionProtectionPolicy>))]
public sealed class NewGameSessionProtectionPolicy : OpenStringEnum<NewGameSessionProtectionPolicy>
{
    private NewGameSessionProtectionPolicy(string value) : base(value)
    {
    }

    public static readonly NewGameSessionProtectionPolicy NoProtection = new("NoProtection");

    public static readonly NewGameSessionProtectionPolicy FullProtection = new("FullProtection");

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
