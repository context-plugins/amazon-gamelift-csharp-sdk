using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

/// <summary>
/// The method used to backfill game sessions created with this matchmaking configuration. MANUAL indicates that the game makes backfill requests or does not use the match backfill feature. AUTOMATIC indicates that GameLift creates backfill requests whenever a game session has one or more open slots. Learn more about manual and automatic backfill in Backfill existing games with FlexMatch. Automatic backfill is not available when FlexMatchMode is set to STANDALONE.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<BackfillModeMatchmakingConfiguration>))]
public sealed class BackfillModeMatchmakingConfiguration : OpenStringEnum<BackfillModeMatchmakingConfiguration>
{
    private BackfillModeMatchmakingConfiguration(string value) : base(value)
    {
    }

    public static readonly BackfillModeMatchmakingConfiguration Automatic = new("AUTOMATIC");

    public static readonly BackfillModeMatchmakingConfiguration Manual = new("MANUAL");

    public TResult Match<TResult>(Func<TResult> onAutomatic, Func<TResult> onManual, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Automatic => onAutomatic(),
            _ when this == Manual => onManual(),
            _ => otherwise(Value)
        };

    public void Match(Action onAutomatic, Action onManual, Action<string> otherwise)
    {
        if (this == Automatic) onAutomatic();
        else if (this == Manual) onManual();
        else otherwise(Value);
    }
}
