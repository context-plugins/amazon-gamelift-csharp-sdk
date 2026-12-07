using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

/// <summary>
/// The current status of player gateway in this location for this container fleet. Note, even if a container fleet has PlayerGatewayMode configured as ENABLED, player gateway might not be available in a specific location. For more information about locations where player gateway is supported, see Amazon GameLift Servers service locations. Possible values include: ENABLED -- Player gateway is available for this container fleet location. DISABLED -- Player gateway is not available for this container fleet location.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<PlayerGatewayStatusAmazonGameLiftContainerFleetApi>))]
public sealed class PlayerGatewayStatusAmazonGameLiftContainerFleetApi : OpenStringEnum<PlayerGatewayStatusAmazonGameLiftContainerFleetApi>
{
    private PlayerGatewayStatusAmazonGameLiftContainerFleetApi(string value) : base(value)
    {
    }

    public static readonly PlayerGatewayStatusAmazonGameLiftContainerFleetApi Disabled = new("DISABLED");

    public static readonly PlayerGatewayStatusAmazonGameLiftContainerFleetApi Enabled = new("ENABLED");

    public TResult Match<TResult>(Func<TResult> onDisabled, Func<TResult> onEnabled, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Disabled => onDisabled(),
            _ when this == Enabled => onEnabled(),
            _ => otherwise(Value)
        };

    public void Match(Action onDisabled, Action onEnabled, Action<string> otherwise)
    {
        if (this == Disabled) onDisabled();
        else if (this == Enabled) onEnabled();
        else otherwise(Value);
    }
}
