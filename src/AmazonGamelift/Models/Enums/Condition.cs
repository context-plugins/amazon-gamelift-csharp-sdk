using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

/// <summary>
/// The condition that the dependency container must reach before the dependent container can start. Valid conditions include: START - The dependency container must have started. COMPLETE - The dependency container has run to completion (exits). Use this condition with nonessential containers, such as those that run a script and then exit. The dependency container can't be an essential container. SUCCESS - The dependency container has run to completion and exited with a zero status. The dependency container can't be an essential container. HEALTHY - The dependency container has passed its Docker h
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Condition>))]
public sealed class Condition : OpenStringEnum<Condition>
{
    private Condition(string value) : base(value)
    {
    }

    public static readonly Condition Start = new("START");

    public static readonly Condition Complete = new("COMPLETE");

    public static readonly Condition Success = new("SUCCESS");

    public static readonly Condition Healthy = new("HEALTHY");

    public TResult Match<TResult>(Func<TResult> onStart,
        Func<TResult> onComplete,
        Func<TResult> onSuccess,
        Func<TResult> onHealthy,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Start => onStart(),
            _ when this == Complete => onComplete(),
            _ when this == Success => onSuccess(),
            _ when this == Healthy => onHealthy(),
            _ => otherwise(Value)
        };

    public void Match(Action onStart, Action onComplete, Action onSuccess, Action onHealthy, Action<string> otherwise)
    {
        if (this == Start) onStart();
        else if (this == Complete) onComplete();
        else if (this == Success) onSuccess();
        else if (this == Healthy) onHealthy();
        else otherwise(Value);
    }
}
