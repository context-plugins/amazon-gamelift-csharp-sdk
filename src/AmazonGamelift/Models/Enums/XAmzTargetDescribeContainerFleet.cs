using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeContainerFleet>))]
public sealed class XAmzTargetDescribeContainerFleet : OpenStringEnum<XAmzTargetDescribeContainerFleet>
{
    private XAmzTargetDescribeContainerFleet(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeContainerFleet GameLiftDescribeContainerFleet = new(
        "GameLift.DescribeContainerFleet");

    public TResult Match<TResult>(Func<TResult> onGameLiftDescribeContainerFleet, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == GameLiftDescribeContainerFleet => onGameLiftDescribeContainerFleet(),
            _ => otherwise(Value)
        };

    public void Match(Action onGameLiftDescribeContainerFleet, Action<string> otherwise)
    {
        if (this == GameLiftDescribeContainerFleet) onGameLiftDescribeContainerFleet();
        else otherwise(Value);
    }
}
