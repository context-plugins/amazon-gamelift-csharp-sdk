using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeContainerGroupDefinition>))]
public sealed class XAmzTargetDescribeContainerGroupDefinition : OpenStringEnum<XAmzTargetDescribeContainerGroupDefinition>
{
    private XAmzTargetDescribeContainerGroupDefinition(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeContainerGroupDefinition GameLiftDescribeContainerGroupDefinition = new(
        "GameLift.DescribeContainerGroupDefinition");

    public TResult Match<TResult>(Func<TResult> onGameLiftDescribeContainerGroupDefinition,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == GameLiftDescribeContainerGroupDefinition => onGameLiftDescribeContainerGroupDefinition(),
            _ => otherwise(Value)
        };

    public void Match(Action onGameLiftDescribeContainerGroupDefinition, Action<string> otherwise)
    {
        if (this == GameLiftDescribeContainerGroupDefinition) onGameLiftDescribeContainerGroupDefinition();
        else otherwise(Value);
    }
}
