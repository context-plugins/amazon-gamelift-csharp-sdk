using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeGameServer>))]
public sealed class XAmzTargetDescribeGameServer : OpenStringEnum<XAmzTargetDescribeGameServer>
{
    private XAmzTargetDescribeGameServer(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeGameServer GameLiftDescribeGameServer = new("GameLift.DescribeGameServer");

    public TResult Match<TResult>(Func<TResult> onGameLiftDescribeGameServer, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == GameLiftDescribeGameServer => onGameLiftDescribeGameServer(),
            _ => otherwise(Value)
        };

    public void Match(Action onGameLiftDescribeGameServer, Action<string> otherwise)
    {
        if (this == GameLiftDescribeGameServer) onGameLiftDescribeGameServer();
        else otherwise(Value);
    }
}
