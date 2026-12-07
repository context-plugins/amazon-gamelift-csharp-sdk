using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

/// <summary>
/// A flag that indicates whether instances in the game server group are protected from early termination. Unprotected instances that have active game servers running might be terminated during a scale-down event, causing players to be dropped from the game. Protected instances cannot be terminated while there are active game servers running except in the event of a forced game server group deletion. An exception to this is with Spot Instances, which can be terminated by Amazon Web Services regardless of protection status.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<GameServerProtectionPolicyGameServerGroup>))]
public sealed class GameServerProtectionPolicyGameServerGroup : OpenStringEnum<GameServerProtectionPolicyGameServerGroup>
{
    private GameServerProtectionPolicyGameServerGroup(string value) : base(value)
    {
    }

    public static readonly GameServerProtectionPolicyGameServerGroup NoProtection = new("NO_PROTECTION");

    public static readonly GameServerProtectionPolicyGameServerGroup FullProtection = new("FULL_PROTECTION");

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
