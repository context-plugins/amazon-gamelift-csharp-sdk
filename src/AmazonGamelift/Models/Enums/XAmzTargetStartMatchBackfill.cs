using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetStartMatchBackfill>))]
public sealed class XAmzTargetStartMatchBackfill : OpenStringEnum<XAmzTargetStartMatchBackfill>
{
    private XAmzTargetStartMatchBackfill(string value) : base(value)
    {
    }

    public static readonly XAmzTargetStartMatchBackfill GameLiftStartMatchBackfill = new("GameLift.StartMatchBackfill");

    public TResult Match<TResult>(Func<TResult> onGameLiftStartMatchBackfill, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == GameLiftStartMatchBackfill => onGameLiftStartMatchBackfill(),
            _ => otherwise(Value)
        };

    public void Match(Action onGameLiftStartMatchBackfill, Action<string> otherwise)
    {
        if (this == GameLiftStartMatchBackfill) onGameLiftStartMatchBackfill();
        else otherwise(Value);
    }
}
