using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

/// <summary>
/// Comparison operator to use when measuring the metric against the threshold value.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ComparisonOperatorPutScalingPolicyInput>))]
public sealed class ComparisonOperatorPutScalingPolicyInput : OpenStringEnum<ComparisonOperatorPutScalingPolicyInput>
{
    private ComparisonOperatorPutScalingPolicyInput(string value) : base(value)
    {
    }

    public static readonly ComparisonOperatorPutScalingPolicyInput GreaterThanOrEqualToThreshold = new(
        "GreaterThanOrEqualToThreshold");

    public static readonly ComparisonOperatorPutScalingPolicyInput GreaterThanThreshold = new("GreaterThanThreshold");

    public static readonly ComparisonOperatorPutScalingPolicyInput LessThanThreshold = new("LessThanThreshold");

    public static readonly ComparisonOperatorPutScalingPolicyInput LessThanOrEqualToThreshold = new(
        "LessThanOrEqualToThreshold");

    public TResult Match<TResult>(Func<TResult> onGreaterThanOrEqualToThreshold,
        Func<TResult> onGreaterThanThreshold,
        Func<TResult> onLessThanThreshold,
        Func<TResult> onLessThanOrEqualToThreshold,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == GreaterThanOrEqualToThreshold => onGreaterThanOrEqualToThreshold(),
            _ when this == GreaterThanThreshold => onGreaterThanThreshold(),
            _ when this == LessThanThreshold => onLessThanThreshold(),
            _ when this == LessThanOrEqualToThreshold => onLessThanOrEqualToThreshold(),
            _ => otherwise(Value)
        };

    public void Match(Action onGreaterThanOrEqualToThreshold,
        Action onGreaterThanThreshold,
        Action onLessThanThreshold,
        Action onLessThanOrEqualToThreshold,
        Action<string> otherwise)
    {
        if (this == GreaterThanOrEqualToThreshold) onGreaterThanOrEqualToThreshold();
        else if (this == GreaterThanThreshold) onGreaterThanThreshold();
        else if (this == LessThanThreshold) onLessThanThreshold();
        else if (this == LessThanOrEqualToThreshold) onLessThanOrEqualToThreshold();
        else otherwise(Value);
    }
}
