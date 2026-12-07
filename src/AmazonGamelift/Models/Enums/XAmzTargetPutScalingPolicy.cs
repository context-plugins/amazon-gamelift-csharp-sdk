using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetPutScalingPolicy>))]
public sealed class XAmzTargetPutScalingPolicy : OpenStringEnum<XAmzTargetPutScalingPolicy>
{
    private XAmzTargetPutScalingPolicy(string value) : base(value)
    {
    }

    public static readonly XAmzTargetPutScalingPolicy GameLiftPutScalingPolicy = new("GameLift.PutScalingPolicy");

    public TResult Match<TResult>(Func<TResult> onGameLiftPutScalingPolicy, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == GameLiftPutScalingPolicy => onGameLiftPutScalingPolicy(),
            _ => otherwise(Value)
        };

    public void Match(Action onGameLiftPutScalingPolicy, Action<string> otherwise)
    {
        if (this == GameLiftPutScalingPolicy) onGameLiftPutScalingPolicy();
        else otherwise(Value);
    }
}
