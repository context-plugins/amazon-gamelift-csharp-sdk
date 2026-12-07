using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeregisterCompute>))]
public sealed class XAmzTargetDeregisterCompute : OpenStringEnum<XAmzTargetDeregisterCompute>
{
    private XAmzTargetDeregisterCompute(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeregisterCompute GameLiftDeregisterCompute = new("GameLift.DeregisterCompute");

    public TResult Match<TResult>(Func<TResult> onGameLiftDeregisterCompute, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == GameLiftDeregisterCompute => onGameLiftDeregisterCompute(),
            _ => otherwise(Value)
        };

    public void Match(Action onGameLiftDeregisterCompute, Action<string> otherwise)
    {
        if (this == GameLiftDeregisterCompute) onGameLiftDeregisterCompute();
        else otherwise(Value);
    }
}
