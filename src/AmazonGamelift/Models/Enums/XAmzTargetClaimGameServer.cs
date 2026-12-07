using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetClaimGameServer>))]
public sealed class XAmzTargetClaimGameServer : OpenStringEnum<XAmzTargetClaimGameServer>
{
    private XAmzTargetClaimGameServer(string value) : base(value)
    {
    }

    public static readonly XAmzTargetClaimGameServer GameLiftClaimGameServer = new("GameLift.ClaimGameServer");

    public TResult Match<TResult>(Func<TResult> onGameLiftClaimGameServer, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == GameLiftClaimGameServer => onGameLiftClaimGameServer(),
            _ => otherwise(Value)
        };

    public void Match(Action onGameLiftClaimGameServer, Action<string> otherwise)
    {
        if (this == GameLiftClaimGameServer) onGameLiftClaimGameServer();
        else otherwise(Value);
    }
}
