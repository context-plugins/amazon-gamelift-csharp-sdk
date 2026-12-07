using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeregisterGameServer>))]
public sealed class XAmzTargetDeregisterGameServer : OpenStringEnum<XAmzTargetDeregisterGameServer>
{
    private XAmzTargetDeregisterGameServer(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeregisterGameServer GameLiftDeregisterGameServer = new(
        "GameLift.DeregisterGameServer");

    public TResult Match<TResult>(Func<TResult> onGameLiftDeregisterGameServer, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == GameLiftDeregisterGameServer => onGameLiftDeregisterGameServer(),
            _ => otherwise(Value)
        };

    public void Match(Action onGameLiftDeregisterGameServer, Action<string> otherwise)
    {
        if (this == GameLiftDeregisterGameServer) onGameLiftDeregisterGameServer();
        else otherwise(Value);
    }
}
