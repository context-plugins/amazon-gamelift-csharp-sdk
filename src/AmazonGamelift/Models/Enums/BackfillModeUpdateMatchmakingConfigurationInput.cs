using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

/// <summary>
/// The method that is used to backfill game sessions created with this matchmaking configuration. Specify MANUAL when your game manages backfill requests manually or does not use the match backfill feature. Specify AUTOMATIC to have GameLift create a match backfill request whenever a game session has one or more open slots. Learn more about manual and automatic backfill in Backfill Existing Games with FlexMatch. Automatic backfill is not available when FlexMatchMode is set to STANDALONE.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<BackfillModeUpdateMatchmakingConfigurationInput>))]
public sealed class BackfillModeUpdateMatchmakingConfigurationInput : OpenStringEnum<BackfillModeUpdateMatchmakingConfigurationInput>
{
    private BackfillModeUpdateMatchmakingConfigurationInput(string value) : base(value)
    {
    }

    public static readonly BackfillModeUpdateMatchmakingConfigurationInput Automatic = new("AUTOMATIC");

    public static readonly BackfillModeUpdateMatchmakingConfigurationInput Manual = new("MANUAL");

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
