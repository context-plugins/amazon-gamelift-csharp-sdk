using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

/// <summary>
/// The game session protection policy to apply to all new game sessions that are started in this fleet. Game sessions that already exist are not affected.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<NewGameSessionProtectionPolicyUpdateContainerFleetInput>))]
public sealed class NewGameSessionProtectionPolicyUpdateContainerFleetInput : OpenStringEnum<NewGameSessionProtectionPolicyUpdateContainerFleetInput>
{
    private NewGameSessionProtectionPolicyUpdateContainerFleetInput(string value) : base(value)
    {
    }

    public static readonly NewGameSessionProtectionPolicyUpdateContainerFleetInput NoProtection = new("NoProtection");

    public static readonly NewGameSessionProtectionPolicyUpdateContainerFleetInput FullProtection = new(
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
