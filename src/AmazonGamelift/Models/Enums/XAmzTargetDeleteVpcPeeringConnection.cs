using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeleteVpcPeeringConnection>))]
public sealed class XAmzTargetDeleteVpcPeeringConnection : OpenStringEnum<XAmzTargetDeleteVpcPeeringConnection>
{
    private XAmzTargetDeleteVpcPeeringConnection(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeleteVpcPeeringConnection GameLiftDeleteVpcPeeringConnection = new(
        "GameLift.DeleteVpcPeeringConnection");

    public TResult Match<TResult>(Func<TResult> onGameLiftDeleteVpcPeeringConnection,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == GameLiftDeleteVpcPeeringConnection => onGameLiftDeleteVpcPeeringConnection(),
            _ => otherwise(Value)
        };

    public void Match(Action onGameLiftDeleteVpcPeeringConnection, Action<string> otherwise)
    {
        if (this == GameLiftDeleteVpcPeeringConnection) onGameLiftDeleteVpcPeeringConnection();
        else otherwise(Value);
    }
}
