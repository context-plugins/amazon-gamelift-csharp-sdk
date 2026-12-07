using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeGameSessionDetails>))]
public sealed class XAmzTargetDescribeGameSessionDetails : OpenStringEnum<XAmzTargetDescribeGameSessionDetails>
{
    private XAmzTargetDescribeGameSessionDetails(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeGameSessionDetails GameLiftDescribeGameSessionDetails = new(
        "GameLift.DescribeGameSessionDetails");

    public TResult Match<TResult>(Func<TResult> onGameLiftDescribeGameSessionDetails,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == GameLiftDescribeGameSessionDetails => onGameLiftDescribeGameSessionDetails(),
            _ => otherwise(Value)
        };

    public void Match(Action onGameLiftDescribeGameSessionDetails, Action<string> otherwise)
    {
        if (this == GameLiftDescribeGameSessionDetails) onGameLiftDescribeGameSessionDetails();
        else otherwise(Value);
    }
}
