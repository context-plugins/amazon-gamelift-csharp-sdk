using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetRegisterGameServer>))]
public sealed class XAmzTargetRegisterGameServer : OpenStringEnum<XAmzTargetRegisterGameServer>
{
    private XAmzTargetRegisterGameServer(string value) : base(value)
    {
    }

    public static readonly XAmzTargetRegisterGameServer GameLiftRegisterGameServer = new("GameLift.RegisterGameServer");

    public TResult Match<TResult>(Func<TResult> onGameLiftRegisterGameServer, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == GameLiftRegisterGameServer => onGameLiftRegisterGameServer(),
            _ => otherwise(Value)
        };

    public void Match(Action onGameLiftRegisterGameServer, Action<string> otherwise)
    {
        if (this == GameLiftRegisterGameServer) onGameLiftRegisterGameServer();
        else otherwise(Value);
    }
}
