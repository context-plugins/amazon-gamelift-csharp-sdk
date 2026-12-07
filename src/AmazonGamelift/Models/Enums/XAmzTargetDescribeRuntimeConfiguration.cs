using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeRuntimeConfiguration>))]
public sealed class XAmzTargetDescribeRuntimeConfiguration : OpenStringEnum<XAmzTargetDescribeRuntimeConfiguration>
{
    private XAmzTargetDescribeRuntimeConfiguration(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeRuntimeConfiguration GameLiftDescribeRuntimeConfiguration = new(
        "GameLift.DescribeRuntimeConfiguration");

    public TResult Match<TResult>(Func<TResult> onGameLiftDescribeRuntimeConfiguration,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == GameLiftDescribeRuntimeConfiguration => onGameLiftDescribeRuntimeConfiguration(),
            _ => otherwise(Value)
        };

    public void Match(Action onGameLiftDescribeRuntimeConfiguration, Action<string> otherwise)
    {
        if (this == GameLiftDescribeRuntimeConfiguration) onGameLiftDescribeRuntimeConfiguration();
        else otherwise(Value);
    }
}
