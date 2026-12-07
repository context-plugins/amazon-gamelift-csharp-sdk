using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

/// <summary>
/// Configures player gateway for your fleet. Player gateway provides benefits such as DDoS protection by rate limiting and validating traffic before it reaches game servers, hiding game server IP addresses from players, and providing updated endpoints when relay endpoints become unhealthy. Note, player gateway is only available for fleets using server SDK 5.x or later game server builds. How it works: When enabled, game clients connect to relay endpoints instead of to your game servers. Player gateway validates player gateway tokens and routes traffic to the appropriate game server. Your game bac
/// </summary>
[JsonConverter(typeof(StringEnumConverter<PlayerGatewayMode>))]
public sealed class PlayerGatewayMode : OpenStringEnum<PlayerGatewayMode>
{
    private PlayerGatewayMode(string value) : base(value)
    {
    }

    public static readonly PlayerGatewayMode Disabled = new("DISABLED");

    public static readonly PlayerGatewayMode Enabled = new("ENABLED");

    public static readonly PlayerGatewayMode Required = new("REQUIRED");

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
