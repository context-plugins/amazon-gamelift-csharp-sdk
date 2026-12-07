using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUpdateGameSession>))]
public sealed class XAmzTargetUpdateGameSession : OpenStringEnum<XAmzTargetUpdateGameSession>
{
    private XAmzTargetUpdateGameSession(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUpdateGameSession GameLiftUpdateGameSession = new("GameLift.UpdateGameSession");

    public TResult Match<TResult>(Func<TResult> onGameLiftUpdateGameSession, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == GameLiftUpdateGameSession => onGameLiftUpdateGameSession(),
            _ => otherwise(Value)
        };

    public void Match(Action onGameLiftUpdateGameSession, Action<string> otherwise)
    {
        if (this == GameLiftUpdateGameSession) onGameLiftUpdateGameSession();
        else otherwise(Value);
    }
}
