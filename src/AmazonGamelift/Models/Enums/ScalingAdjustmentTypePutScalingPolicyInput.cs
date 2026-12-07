using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

/// <summary>
/// The type of adjustment to make to a fleet's instance count: ChangeInCapacity -- add (or subtract) the scaling adjustment value from the current instance count. Positive values scale up while negative values scale down. ExactCapacity -- set the instance count to the scaling adjustment value. PercentChangeInCapacity -- increase or reduce the current instance count by the scaling adjustment, read as a percentage. Positive values scale up while negative values scale down; for example, a value of "-10" scales the fleet down by 10%.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ScalingAdjustmentTypePutScalingPolicyInput>))]
public sealed class ScalingAdjustmentTypePutScalingPolicyInput : OpenStringEnum<ScalingAdjustmentTypePutScalingPolicyInput>
{
    private ScalingAdjustmentTypePutScalingPolicyInput(string value) : base(value)
    {
    }

    public static readonly ScalingAdjustmentTypePutScalingPolicyInput ChangeInCapacity = new("ChangeInCapacity");

    public static readonly ScalingAdjustmentTypePutScalingPolicyInput ExactCapacity = new("ExactCapacity");

    public static readonly ScalingAdjustmentTypePutScalingPolicyInput PercentChangeInCapacity = new(
        "PercentChangeInCapacity");

    public TResult Match<TResult>(Func<TResult> onChangeInCapacity,
        Func<TResult> onExactCapacity,
        Func<TResult> onPercentChangeInCapacity,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ChangeInCapacity => onChangeInCapacity(),
            _ when this == ExactCapacity => onExactCapacity(),
            _ when this == PercentChangeInCapacity => onPercentChangeInCapacity(),
            _ => otherwise(Value)
        };

    public void Match(Action onChangeInCapacity,
        Action onExactCapacity,
        Action onPercentChangeInCapacity,
        Action<string> otherwise)
    {
        if (this == ChangeInCapacity) onChangeInCapacity();
        else if (this == ExactCapacity) onExactCapacity();
        else if (this == PercentChangeInCapacity) onPercentChangeInCapacity();
        else otherwise(Value);
    }
}
