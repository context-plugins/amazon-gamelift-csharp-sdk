using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetCreateScript>))]
public sealed class XAmzTargetCreateScript : OpenStringEnum<XAmzTargetCreateScript>
{
    private XAmzTargetCreateScript(string value) : base(value)
    {
    }

    public static readonly XAmzTargetCreateScript GameLiftCreateScript = new("GameLift.CreateScript");

    public TResult Match<TResult>(Func<TResult> onGameLiftCreateScript, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == GameLiftCreateScript => onGameLiftCreateScript(),
            _ => otherwise(Value)
        };

    public void Match(Action onGameLiftCreateScript, Action<string> otherwise)
    {
        if (this == GameLiftCreateScript) onGameLiftCreateScript();
        else otherwise(Value);
    }
}
