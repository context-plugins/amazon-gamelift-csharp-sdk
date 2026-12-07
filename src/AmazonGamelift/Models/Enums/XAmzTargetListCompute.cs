using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListCompute>))]
public sealed class XAmzTargetListCompute : OpenStringEnum<XAmzTargetListCompute>
{
    private XAmzTargetListCompute(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListCompute GameLiftListCompute = new("GameLift.ListCompute");

    public TResult Match<TResult>(Func<TResult> onGameLiftListCompute, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == GameLiftListCompute => onGameLiftListCompute(),
            _ => otherwise(Value)
        };

    public void Match(Action onGameLiftListCompute, Action<string> otherwise)
    {
        if (this == GameLiftListCompute) onGameLiftListCompute();
        else otherwise(Value);
    }
}
