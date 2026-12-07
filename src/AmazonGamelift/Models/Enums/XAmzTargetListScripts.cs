using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListScripts>))]
public sealed class XAmzTargetListScripts : OpenStringEnum<XAmzTargetListScripts>
{
    private XAmzTargetListScripts(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListScripts GameLiftListScripts = new("GameLift.ListScripts");

    public TResult Match<TResult>(Func<TResult> onGameLiftListScripts, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == GameLiftListScripts => onGameLiftListScripts(),
            _ => otherwise(Value)
        };

    public void Match(Action onGameLiftListScripts, Action<string> otherwise)
    {
        if (this == GameLiftListScripts) onGameLiftListScripts();
        else otherwise(Value);
    }
}
