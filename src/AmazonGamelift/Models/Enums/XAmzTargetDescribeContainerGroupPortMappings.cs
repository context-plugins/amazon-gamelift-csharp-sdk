using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeContainerGroupPortMappings>))]
public sealed class XAmzTargetDescribeContainerGroupPortMappings : OpenStringEnum<XAmzTargetDescribeContainerGroupPortMappings>
{
    private XAmzTargetDescribeContainerGroupPortMappings(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeContainerGroupPortMappings GameLiftDescribeContainerGroupPortMappings = new(
        "GameLift.DescribeContainerGroupPortMappings");

    public TResult Match<TResult>(Func<TResult> onGameLiftDescribeContainerGroupPortMappings,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == GameLiftDescribeContainerGroupPortMappings => onGameLiftDescribeContainerGroupPortMappings(),
            _ => otherwise(Value)
        };

    public void Match(Action onGameLiftDescribeContainerGroupPortMappings, Action<string> otherwise)
    {
        if (this == GameLiftDescribeContainerGroupPortMappings) onGameLiftDescribeContainerGroupPortMappings();
        else otherwise(Value);
    }
}
