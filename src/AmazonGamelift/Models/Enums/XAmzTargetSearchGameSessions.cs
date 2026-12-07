using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetSearchGameSessions>))]
public sealed class XAmzTargetSearchGameSessions : OpenStringEnum<XAmzTargetSearchGameSessions>
{
    private XAmzTargetSearchGameSessions(string value) : base(value)
    {
    }

    public static readonly XAmzTargetSearchGameSessions GameLiftSearchGameSessions = new("GameLift.SearchGameSessions");

    public TResult Match<TResult>(Func<TResult> onGameLiftSearchGameSessions, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == GameLiftSearchGameSessions => onGameLiftSearchGameSessions(),
            _ => otherwise(Value)
        };

    public void Match(Action onGameLiftSearchGameSessions, Action<string> otherwise)
    {
        if (this == GameLiftSearchGameSessions) onGameLiftSearchGameSessions();
        else otherwise(Value);
    }
}
