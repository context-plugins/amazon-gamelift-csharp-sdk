using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeVpcPeeringAuthorizations>))]
public sealed class XAmzTargetDescribeVpcPeeringAuthorizations : OpenStringEnum<XAmzTargetDescribeVpcPeeringAuthorizations>
{
    private XAmzTargetDescribeVpcPeeringAuthorizations(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeVpcPeeringAuthorizations GameLiftDescribeVpcPeeringAuthorizations = new(
        "GameLift.DescribeVpcPeeringAuthorizations");

    public TResult Match<TResult>(Func<TResult> onGameLiftDescribeVpcPeeringAuthorizations,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == GameLiftDescribeVpcPeeringAuthorizations => onGameLiftDescribeVpcPeeringAuthorizations(),
            _ => otherwise(Value)
        };

    public void Match(Action onGameLiftDescribeVpcPeeringAuthorizations, Action<string> otherwise)
    {
        if (this == GameLiftDescribeVpcPeeringAuthorizations) onGameLiftDescribeVpcPeeringAuthorizations();
        else otherwise(Value);
    }
}
