using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetCreatePlayerSessions>))]
public sealed class XAmzTargetCreatePlayerSessions : OpenStringEnum<XAmzTargetCreatePlayerSessions>
{
    private XAmzTargetCreatePlayerSessions(string value) : base(value)
    {
    }

    public static readonly XAmzTargetCreatePlayerSessions GameLiftCreatePlayerSessions = new(
        "GameLift.CreatePlayerSessions");

    public TResult Match<TResult>(Func<TResult> onGameLiftCreatePlayerSessions, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == GameLiftCreatePlayerSessions => onGameLiftCreatePlayerSessions(),
            _ => otherwise(Value)
        };

    public void Match(Action onGameLiftCreatePlayerSessions, Action<string> otherwise)
    {
        if (this == GameLiftCreatePlayerSessions) onGameLiftCreatePlayerSessions();
        else otherwise(Value);
    }
}
