using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetRegisterCompute>))]
public sealed class XAmzTargetRegisterCompute : OpenStringEnum<XAmzTargetRegisterCompute>
{
    private XAmzTargetRegisterCompute(string value) : base(value)
    {
    }

    public static readonly XAmzTargetRegisterCompute GameLiftRegisterCompute = new("GameLift.RegisterCompute");

    public TResult Match<TResult>(Func<TResult> onGameLiftRegisterCompute, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == GameLiftRegisterCompute => onGameLiftRegisterCompute(),
            _ => otherwise(Value)
        };

    public void Match(Action onGameLiftRegisterCompute, Action<string> otherwise)
    {
        if (this == GameLiftRegisterCompute) onGameLiftRegisterCompute();
        else otherwise(Value);
    }
}
