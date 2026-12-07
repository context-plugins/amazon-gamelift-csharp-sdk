using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

/// <summary>
/// The method to use to terminate the game session. Available methods include: TRIGGER_ON_PROCESS_TERMINATE – Prompts the Amazon GameLift Servers service to send an OnProcessTerminate() callback to the server process and initiate the normal game session shutdown sequence. The OnProcessTerminate method, which is implemented in the game server code, must include a call to the server SDK action ProcessEnding(), which is how the server process signals to Amazon GameLift Servers that a game session is ending. If the server process doesn't call ProcessEnding(), the game session termination won't conclu
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TerminationMode>))]
public sealed class TerminationMode : OpenStringEnum<TerminationMode>
{
    private TerminationMode(string value) : base(value)
    {
    }

    public static readonly TerminationMode TriggerOnProcessTerminate = new("TRIGGER_ON_PROCESS_TERMINATE");

    public static readonly TerminationMode ForceTerminate = new("FORCE_TERMINATE");

    public TResult Match<TResult>(Func<TResult> onTriggerOnProcessTerminate,
        Func<TResult> onForceTerminate,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == TriggerOnProcessTerminate => onTriggerOnProcessTerminate(),
            _ when this == ForceTerminate => onForceTerminate(),
            _ => otherwise(Value)
        };

    public void Match(Action onTriggerOnProcessTerminate, Action onForceTerminate, Action<string> otherwise)
    {
        if (this == TriggerOnProcessTerminate) onTriggerOnProcessTerminate();
        else if (this == ForceTerminate) onForceTerminate();
        else otherwise(Value);
    }
}
