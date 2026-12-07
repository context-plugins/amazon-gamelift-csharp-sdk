using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetInstanceAccess>))]
public sealed class XAmzTargetGetInstanceAccess : OpenStringEnum<XAmzTargetGetInstanceAccess>
{
    private XAmzTargetGetInstanceAccess(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetInstanceAccess GameLiftGetInstanceAccess = new("GameLift.GetInstanceAccess");

    public TResult Match<TResult>(Func<TResult> onGameLiftGetInstanceAccess, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == GameLiftGetInstanceAccess => onGameLiftGetInstanceAccess(),
            _ => otherwise(Value)
        };

    public void Match(Action onGameLiftGetInstanceAccess, Action<string> otherwise)
    {
        if (this == GameLiftGetInstanceAccess) onGameLiftGetInstanceAccess();
        else otherwise(Value);
    }
}
