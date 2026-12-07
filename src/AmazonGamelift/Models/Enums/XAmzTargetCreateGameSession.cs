using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetCreateGameSession>))]
public sealed class XAmzTargetCreateGameSession : OpenStringEnum<XAmzTargetCreateGameSession>
{
    private XAmzTargetCreateGameSession(string value) : base(value)
    {
    }

    public static readonly XAmzTargetCreateGameSession GameLiftCreateGameSession = new("GameLift.CreateGameSession");

    public TResult Match<TResult>(Func<TResult> onGameLiftCreateGameSession, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == GameLiftCreateGameSession => onGameLiftCreateGameSession(),
            _ => otherwise(Value)
        };

    public void Match(Action onGameLiftCreateGameSession, Action<string> otherwise)
    {
        if (this == GameLiftCreateGameSession) onGameLiftCreateGameSession();
        else otherwise(Value);
    }
}
