using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUpdateScript>))]
public sealed class XAmzTargetUpdateScript : OpenStringEnum<XAmzTargetUpdateScript>
{
    private XAmzTargetUpdateScript(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUpdateScript GameLiftUpdateScript = new("GameLift.UpdateScript");

    public TResult Match<TResult>(Func<TResult> onGameLiftUpdateScript, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == GameLiftUpdateScript => onGameLiftUpdateScript(),
            _ => otherwise(Value)
        };

    public void Match(Action onGameLiftUpdateScript, Action<string> otherwise)
    {
        if (this == GameLiftUpdateScript) onGameLiftUpdateScript();
        else otherwise(Value);
    }
}
