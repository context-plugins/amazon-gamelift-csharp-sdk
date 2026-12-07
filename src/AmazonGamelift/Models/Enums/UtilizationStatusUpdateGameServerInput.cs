using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

/// <summary>
/// Indicates if the game server is available or is currently hosting gameplay. You can update a game server status from AVAILABLE to UTILIZED, but you can't change the status from UTILIZED to AVAILABLE.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<UtilizationStatusUpdateGameServerInput>))]
public sealed class UtilizationStatusUpdateGameServerInput : OpenStringEnum<UtilizationStatusUpdateGameServerInput>
{
    private UtilizationStatusUpdateGameServerInput(string value) : base(value)
    {
    }

    public static readonly UtilizationStatusUpdateGameServerInput Available = new("AVAILABLE");

    public static readonly UtilizationStatusUpdateGameServerInput Utilized = new("UTILIZED");

    public TResult Match<TResult>(Func<TResult> onAvailable,
        Func<TResult> onUtilized,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Available => onAvailable(),
            _ when this == Utilized => onUtilized(),
            _ => otherwise(Value)
        };

    public void Match(Action onAvailable, Action onUtilized, Action<string> otherwise)
    {
        if (this == Available) onAvailable();
        else if (this == Utilized) onUtilized();
        else otherwise(Value);
    }
}
