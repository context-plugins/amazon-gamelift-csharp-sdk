using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeScript>))]
public sealed class XAmzTargetDescribeScript : OpenStringEnum<XAmzTargetDescribeScript>
{
    private XAmzTargetDescribeScript(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeScript GameLiftDescribeScript = new("GameLift.DescribeScript");

    public TResult Match<TResult>(Func<TResult> onGameLiftDescribeScript, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == GameLiftDescribeScript => onGameLiftDescribeScript(),
            _ => otherwise(Value)
        };

    public void Match(Action onGameLiftDescribeScript, Action<string> otherwise)
    {
        if (this == GameLiftDescribeScript) onGameLiftDescribeScript();
        else otherwise(Value);
    }
}
