using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeleteScalingPolicy>))]
public sealed class XAmzTargetDeleteScalingPolicy : OpenStringEnum<XAmzTargetDeleteScalingPolicy>
{
    private XAmzTargetDeleteScalingPolicy(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeleteScalingPolicy GameLiftDeleteScalingPolicy = new(
        "GameLift.DeleteScalingPolicy");

    public TResult Match<TResult>(Func<TResult> onGameLiftDeleteScalingPolicy, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == GameLiftDeleteScalingPolicy => onGameLiftDeleteScalingPolicy(),
            _ => otherwise(Value)
        };

    public void Match(Action onGameLiftDeleteScalingPolicy, Action<string> otherwise)
    {
        if (this == GameLiftDeleteScalingPolicy) onGameLiftDeleteScalingPolicy();
        else otherwise(Value);
    }
}
