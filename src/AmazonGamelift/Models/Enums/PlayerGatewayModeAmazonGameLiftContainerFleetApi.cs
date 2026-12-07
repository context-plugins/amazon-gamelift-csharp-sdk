using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

/// <summary>
/// Indicates whether player gateway is enabled for this container fleet. Player gateway provides benefits such as DDoS protection with negligible impact to latency. If ENABLED or REQUIRED, game clients can use player gateway to connect with the game server. If DISABLED, game clients cannot use player gateway. Instead, they have to directly connect to the game server.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<PlayerGatewayModeAmazonGameLiftContainerFleetApi>))]
public sealed class PlayerGatewayModeAmazonGameLiftContainerFleetApi : OpenStringEnum<PlayerGatewayModeAmazonGameLiftContainerFleetApi>
{
    private PlayerGatewayModeAmazonGameLiftContainerFleetApi(string value) : base(value)
    {
    }

    public static readonly PlayerGatewayModeAmazonGameLiftContainerFleetApi Disabled = new("DISABLED");

    public static readonly PlayerGatewayModeAmazonGameLiftContainerFleetApi Enabled = new("ENABLED");

    public static readonly PlayerGatewayModeAmazonGameLiftContainerFleetApi Required = new("REQUIRED");

    public TResult Match<TResult>(Func<TResult> onDisabled,
        Func<TResult> onEnabled,
        Func<TResult> onRequired,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Disabled => onDisabled(),
            _ when this == Enabled => onEnabled(),
            _ when this == Required => onRequired(),
            _ => otherwise(Value)
        };

    public void Match(Action onDisabled, Action onEnabled, Action onRequired, Action<string> otherwise)
    {
        if (this == Disabled) onDisabled();
        else if (this == Enabled) onEnabled();
        else if (this == Required) onRequired();
        else otherwise(Value);
    }
}
