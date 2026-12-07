using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUpdateGameServer>))]
public sealed class XAmzTargetUpdateGameServer : OpenStringEnum<XAmzTargetUpdateGameServer>
{
    private XAmzTargetUpdateGameServer(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUpdateGameServer GameLiftUpdateGameServer = new("GameLift.UpdateGameServer");

    public TResult Match<TResult>(Func<TResult> onGameLiftUpdateGameServer, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == GameLiftUpdateGameServer => onGameLiftUpdateGameServer(),
            _ => otherwise(Value)
        };

    public void Match(Action onGameLiftUpdateGameServer, Action<string> otherwise)
    {
        if (this == GameLiftUpdateGameServer) onGameLiftUpdateGameServer();
        else otherwise(Value);
    }
}
