using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetCreateVpcPeeringConnection>))]
public sealed class XAmzTargetCreateVpcPeeringConnection : OpenStringEnum<XAmzTargetCreateVpcPeeringConnection>
{
    private XAmzTargetCreateVpcPeeringConnection(string value) : base(value)
    {
    }

    public static readonly XAmzTargetCreateVpcPeeringConnection GameLiftCreateVpcPeeringConnection = new(
        "GameLift.CreateVpcPeeringConnection");

    public TResult Match<TResult>(Func<TResult> onGameLiftCreateVpcPeeringConnection,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == GameLiftCreateVpcPeeringConnection => onGameLiftCreateVpcPeeringConnection(),
            _ => otherwise(Value)
        };

    public void Match(Action onGameLiftCreateVpcPeeringConnection, Action<string> otherwise)
    {
        if (this == GameLiftCreateVpcPeeringConnection) onGameLiftCreateVpcPeeringConnection();
        else otherwise(Value);
    }
}
