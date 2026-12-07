using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

/// <summary>
/// Indicates whether the game server is currently available for new games or is busy. Possible statuses include: AVAILABLE - The game server is available to be claimed. A game server that has been claimed remains in this status until it reports game hosting activity. UTILIZED - The game server is currently hosting a game session with players.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<UtilizationStatus>))]
public sealed class UtilizationStatus : OpenStringEnum<UtilizationStatus>
{
    private UtilizationStatus(string value) : base(value)
    {
    }

    public static readonly UtilizationStatus Available = new("AVAILABLE");

    public static readonly UtilizationStatus Utilized = new("UTILIZED");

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
