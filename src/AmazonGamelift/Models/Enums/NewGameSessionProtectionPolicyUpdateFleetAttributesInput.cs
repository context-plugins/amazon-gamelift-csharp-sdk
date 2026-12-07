using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

/// <summary>
/// The game session protection policy to apply to all new game sessions created in this fleet. Game sessions that already exist are not affected. You can set protection for individual game sessions using UpdateGameSession . NoProtection -- The game session can be terminated during a scale-down event. FullProtection -- If the game session is in an ACTIVE status, it cannot be terminated during a scale-down event.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<NewGameSessionProtectionPolicyUpdateFleetAttributesInput>))]
public sealed class NewGameSessionProtectionPolicyUpdateFleetAttributesInput : OpenStringEnum<NewGameSessionProtectionPolicyUpdateFleetAttributesInput>
{
    private NewGameSessionProtectionPolicyUpdateFleetAttributesInput(string value) : base(value)
    {
    }

    public static readonly NewGameSessionProtectionPolicyUpdateFleetAttributesInput NoProtection = new("NoProtection");

    public static readonly NewGameSessionProtectionPolicyUpdateFleetAttributesInput FullProtection = new(
        "FullProtection");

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
