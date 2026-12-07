using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

/// <summary>
/// The type of scaling policy to create. For a target-based policy, set the parameter MetricName to 'PercentAvailableGameSessions' and specify a TargetConfiguration. For a rule-based policy set the following parameters: MetricName, ComparisonOperator, Threshold, EvaluationPeriods, ScalingAdjustmentType, and ScalingAdjustment.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<PolicyType>))]
public sealed class PolicyType : OpenStringEnum<PolicyType>
{
    private PolicyType(string value) : base(value)
    {
    }

    public static readonly PolicyType RuleBased = new("RuleBased");

    public static readonly PolicyType TargetBased = new("TargetBased");

    public TResult Match<TResult>(Func<TResult> onRuleBased,
        Func<TResult> onTargetBased,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == RuleBased => onRuleBased(),
            _ when this == TargetBased => onTargetBased(),
            _ => otherwise(Value)
        };

    public void Match(Action onRuleBased, Action onTargetBased, Action<string> otherwise)
    {
        if (this == RuleBased) onRuleBased();
        else if (this == TargetBased) onTargetBased();
        else otherwise(Value);
    }
}
