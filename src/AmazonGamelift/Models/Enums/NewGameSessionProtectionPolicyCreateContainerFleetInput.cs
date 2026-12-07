using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

/// <summary>
/// Determines whether Amazon GameLift Servers can shut down game sessions on the fleet that are actively running and hosting players. Amazon GameLift Servers might prompt an instance shutdown when scaling down fleet capacity or when retiring unhealthy instances. You can also set game session protection for individual game sessions using UpdateGameSession. NoProtection -- Game sessions can be shut down during active gameplay. FullProtection -- Game sessions in ACTIVE status can't be shut down. By default, this property is set to NoProtection.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<NewGameSessionProtectionPolicyCreateContainerFleetInput>))]
public sealed class NewGameSessionProtectionPolicyCreateContainerFleetInput : OpenStringEnum<NewGameSessionProtectionPolicyCreateContainerFleetInput>
{
    private NewGameSessionProtectionPolicyCreateContainerFleetInput(string value) : base(value)
    {
    }

    public static readonly NewGameSessionProtectionPolicyCreateContainerFleetInput NoProtection = new("NoProtection");

    public static readonly NewGameSessionProtectionPolicyCreateContainerFleetInput FullProtection = new(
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
