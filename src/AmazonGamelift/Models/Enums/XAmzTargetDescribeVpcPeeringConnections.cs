using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeVpcPeeringConnections>))]
public sealed class XAmzTargetDescribeVpcPeeringConnections : OpenStringEnum<XAmzTargetDescribeVpcPeeringConnections>
{
    private XAmzTargetDescribeVpcPeeringConnections(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeVpcPeeringConnections GameLiftDescribeVpcPeeringConnections = new(
        "GameLift.DescribeVpcPeeringConnections");

    public TResult Match<TResult>(Func<TResult> onGameLiftDescribeVpcPeeringConnections,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == GameLiftDescribeVpcPeeringConnections => onGameLiftDescribeVpcPeeringConnections(),
            _ => otherwise(Value)
        };

    public void Match(Action onGameLiftDescribeVpcPeeringConnections, Action<string> otherwise)
    {
        if (this == GameLiftDescribeVpcPeeringConnections) onGameLiftDescribeVpcPeeringConnections();
        else otherwise(Value);
    }
}
