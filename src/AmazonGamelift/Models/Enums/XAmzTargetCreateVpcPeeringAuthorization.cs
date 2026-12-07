using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetCreateVpcPeeringAuthorization>))]
public sealed class XAmzTargetCreateVpcPeeringAuthorization : OpenStringEnum<XAmzTargetCreateVpcPeeringAuthorization>
{
    private XAmzTargetCreateVpcPeeringAuthorization(string value) : base(value)
    {
    }

    public static readonly XAmzTargetCreateVpcPeeringAuthorization GameLiftCreateVpcPeeringAuthorization = new(
        "GameLift.CreateVpcPeeringAuthorization");

    public TResult Match<TResult>(Func<TResult> onGameLiftCreateVpcPeeringAuthorization,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == GameLiftCreateVpcPeeringAuthorization => onGameLiftCreateVpcPeeringAuthorization(),
            _ => otherwise(Value)
        };

    public void Match(Action onGameLiftCreateVpcPeeringAuthorization, Action<string> otherwise)
    {
        if (this == GameLiftCreateVpcPeeringAuthorization) onGameLiftCreateVpcPeeringAuthorization();
        else otherwise(Value);
    }
}
