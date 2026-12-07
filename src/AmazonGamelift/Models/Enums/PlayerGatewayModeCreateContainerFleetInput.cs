using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

/// <summary>
/// Configures player gateway for your fleet. Player gateway provides benefits such as DDoS protection by rate limiting and validating traffic before it reaches game servers, hiding game server IP addresses from players, and providing updated endpoints when relay endpoints become unhealthy. How it works: When enabled, game clients connect to relay endpoints instead of to your game servers. Player gateway validates player gateway tokens and routes traffic to the appropriate game server. Your game backend calls GetPlayerConnectionDetails to retrieve relay endpoints and player gateway tokens for your
/// </summary>
[JsonConverter(typeof(StringEnumConverter<PlayerGatewayModeCreateContainerFleetInput>))]
public sealed class PlayerGatewayModeCreateContainerFleetInput : OpenStringEnum<PlayerGatewayModeCreateContainerFleetInput>
{
    private PlayerGatewayModeCreateContainerFleetInput(string value) : base(value)
    {
    }

    public static readonly PlayerGatewayModeCreateContainerFleetInput Disabled = new("DISABLED");

    public static readonly PlayerGatewayModeCreateContainerFleetInput Enabled = new("ENABLED");

    public static readonly PlayerGatewayModeCreateContainerFleetInput Required = new("REQUIRED");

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
