using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeCompute>))]
public sealed class XAmzTargetDescribeCompute : OpenStringEnum<XAmzTargetDescribeCompute>
{
    private XAmzTargetDescribeCompute(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeCompute GameLiftDescribeCompute = new("GameLift.DescribeCompute");

    public TResult Match<TResult>(Func<TResult> onGameLiftDescribeCompute, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == GameLiftDescribeCompute => onGameLiftDescribeCompute(),
            _ => otherwise(Value)
        };

    public void Match(Action onGameLiftDescribeCompute, Action<string> otherwise)
    {
        if (this == GameLiftDescribeCompute) onGameLiftDescribeCompute();
        else otherwise(Value);
    }
}
