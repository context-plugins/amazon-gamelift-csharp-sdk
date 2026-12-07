using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeleteVpcPeeringAuthorization>))]
public sealed class XAmzTargetDeleteVpcPeeringAuthorization : OpenStringEnum<XAmzTargetDeleteVpcPeeringAuthorization>
{
    private XAmzTargetDeleteVpcPeeringAuthorization(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeleteVpcPeeringAuthorization GameLiftDeleteVpcPeeringAuthorization = new(
        "GameLift.DeleteVpcPeeringAuthorization");

    public TResult Match<TResult>(Func<TResult> onGameLiftDeleteVpcPeeringAuthorization,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == GameLiftDeleteVpcPeeringAuthorization => onGameLiftDeleteVpcPeeringAuthorization(),
            _ => otherwise(Value)
        };

    public void Match(Action onGameLiftDeleteVpcPeeringAuthorization, Action<string> otherwise)
    {
        if (this == GameLiftDeleteVpcPeeringAuthorization) onGameLiftDeleteVpcPeeringAuthorization();
        else otherwise(Value);
    }
}
