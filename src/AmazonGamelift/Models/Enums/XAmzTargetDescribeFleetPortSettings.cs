using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeFleetPortSettings>))]
public sealed class XAmzTargetDescribeFleetPortSettings : OpenStringEnum<XAmzTargetDescribeFleetPortSettings>
{
    private XAmzTargetDescribeFleetPortSettings(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeFleetPortSettings GameLiftDescribeFleetPortSettings = new(
        "GameLift.DescribeFleetPortSettings");

    public TResult Match<TResult>(Func<TResult> onGameLiftDescribeFleetPortSettings, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == GameLiftDescribeFleetPortSettings => onGameLiftDescribeFleetPortSettings(),
            _ => otherwise(Value)
        };

    public void Match(Action onGameLiftDescribeFleetPortSettings, Action<string> otherwise)
    {
        if (this == GameLiftDescribeFleetPortSettings) onGameLiftDescribeFleetPortSettings();
        else otherwise(Value);
    }
}
