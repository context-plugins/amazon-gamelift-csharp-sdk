using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetTerminateGameSession>))]
public sealed class XAmzTargetTerminateGameSession : OpenStringEnum<XAmzTargetTerminateGameSession>
{
    private XAmzTargetTerminateGameSession(string value) : base(value)
    {
    }

    public static readonly XAmzTargetTerminateGameSession GameLiftTerminateGameSession = new(
        "GameLift.TerminateGameSession");

    public TResult Match<TResult>(Func<TResult> onGameLiftTerminateGameSession, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == GameLiftTerminateGameSession => onGameLiftTerminateGameSession(),
            _ => otherwise(Value)
        };

    public void Match(Action onGameLiftTerminateGameSession, Action<string> otherwise)
    {
        if (this == GameLiftTerminateGameSession) onGameLiftTerminateGameSession();
        else otherwise(Value);
    }
}
