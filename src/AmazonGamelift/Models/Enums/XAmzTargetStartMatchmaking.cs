using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetStartMatchmaking>))]
public sealed class XAmzTargetStartMatchmaking : OpenStringEnum<XAmzTargetStartMatchmaking>
{
    private XAmzTargetStartMatchmaking(string value) : base(value)
    {
    }

    public static readonly XAmzTargetStartMatchmaking GameLiftStartMatchmaking = new("GameLift.StartMatchmaking");

    public TResult Match<TResult>(Func<TResult> onGameLiftStartMatchmaking, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == GameLiftStartMatchmaking => onGameLiftStartMatchmaking(),
            _ => otherwise(Value)
        };

    public void Match(Action onGameLiftStartMatchmaking, Action<string> otherwise)
    {
        if (this == GameLiftStartMatchmaking) onGameLiftStartMatchmaking();
        else otherwise(Value);
    }
}
