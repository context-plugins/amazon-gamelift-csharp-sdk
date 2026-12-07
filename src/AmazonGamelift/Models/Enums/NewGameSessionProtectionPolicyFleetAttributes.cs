using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

/// <summary>
/// The type of game session protection to set on all new instances that are started in the fleet. This attribute is used with fleets where ComputeType is EC2. NoProtection -- The game session can be terminated during a scale-down event. FullProtection -- If the game session is in an ACTIVE status, it cannot be terminated during a scale-down event.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<NewGameSessionProtectionPolicyFleetAttributes>))]
public sealed class NewGameSessionProtectionPolicyFleetAttributes : OpenStringEnum<NewGameSessionProtectionPolicyFleetAttributes>
{
    private NewGameSessionProtectionPolicyFleetAttributes(string value) : base(value)
    {
    }

    public static readonly NewGameSessionProtectionPolicyFleetAttributes NoProtection = new("NoProtection");

    public static readonly NewGameSessionProtectionPolicyFleetAttributes FullProtection = new("FullProtection");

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
