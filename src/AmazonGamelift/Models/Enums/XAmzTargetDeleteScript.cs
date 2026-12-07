using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeleteScript>))]
public sealed class XAmzTargetDeleteScript : OpenStringEnum<XAmzTargetDeleteScript>
{
    private XAmzTargetDeleteScript(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeleteScript GameLiftDeleteScript = new("GameLift.DeleteScript");

    public TResult Match<TResult>(Func<TResult> onGameLiftDeleteScript, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == GameLiftDeleteScript => onGameLiftDeleteScript(),
            _ => otherwise(Value)
        };

    public void Match(Action onGameLiftDeleteScript, Action<string> otherwise)
    {
        if (this == GameLiftDeleteScript) onGameLiftDeleteScript();
        else otherwise(Value);
    }
}
