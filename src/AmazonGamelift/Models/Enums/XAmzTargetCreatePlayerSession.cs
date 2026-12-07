using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetCreatePlayerSession>))]
public sealed class XAmzTargetCreatePlayerSession : OpenStringEnum<XAmzTargetCreatePlayerSession>
{
    private XAmzTargetCreatePlayerSession(string value) : base(value)
    {
    }

    public static readonly XAmzTargetCreatePlayerSession GameLiftCreatePlayerSession = new(
        "GameLift.CreatePlayerSession");

    public TResult Match<TResult>(Func<TResult> onGameLiftCreatePlayerSession, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == GameLiftCreatePlayerSession => onGameLiftCreatePlayerSession(),
            _ => otherwise(Value)
        };

    public void Match(Action onGameLiftCreatePlayerSession, Action<string> otherwise)
    {
        if (this == GameLiftCreatePlayerSession) onGameLiftCreatePlayerSession();
        else otherwise(Value);
    }
}
