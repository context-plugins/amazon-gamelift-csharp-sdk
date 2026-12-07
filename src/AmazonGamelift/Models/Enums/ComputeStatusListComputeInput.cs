using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

/// <summary>
/// The status of computes in a managed container fleet, based on the success of the latest update deployment. ACTIVE -- The compute is deployed with the correct container definitions. It is ready to process game servers and host game sessions. IMPAIRED -- An update deployment to the compute failed, and the compute is deployed with incorrect container definitions.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ComputeStatusListComputeInput>))]
public sealed class ComputeStatusListComputeInput : OpenStringEnum<ComputeStatusListComputeInput>
{
    private ComputeStatusListComputeInput(string value) : base(value)
    {
    }

    public static readonly ComputeStatusListComputeInput Active = new("ACTIVE");

    public static readonly ComputeStatusListComputeInput Impaired = new("IMPAIRED");

    public TResult Match<TResult>(Func<TResult> onActive, Func<TResult> onImpaired, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Active => onActive(),
            _ when this == Impaired => onImpaired(),
            _ => otherwise(Value)
        };

    public void Match(Action onActive, Action onImpaired, Action<string> otherwise)
    {
        if (this == Active) onActive();
        else if (this == Impaired) onImpaired();
        else otherwise(Value);
    }
}
