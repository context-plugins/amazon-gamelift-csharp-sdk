using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTarget>))]
public sealed class XAmzTarget : OpenStringEnum<XAmzTarget>
{
    private XAmzTarget(string value) : base(value)
    {
    }

    public static readonly XAmzTarget GameLiftAcceptMatch = new("GameLift.AcceptMatch");

    public TResult Match<TResult>(Func<TResult> onGameLiftAcceptMatch, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == GameLiftAcceptMatch => onGameLiftAcceptMatch(),
            _ => otherwise(Value)
        };

    public void Match(Action onGameLiftAcceptMatch, Action<string> otherwise)
    {
        if (this == GameLiftAcceptMatch) onGameLiftAcceptMatch();
        else otherwise(Value);
    }
}
