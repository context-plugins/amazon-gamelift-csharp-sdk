using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetStartFleetActions>))]
public sealed class XAmzTargetStartFleetActions : OpenStringEnum<XAmzTargetStartFleetActions>
{
    private XAmzTargetStartFleetActions(string value) : base(value)
    {
    }

    public static readonly XAmzTargetStartFleetActions GameLiftStartFleetActions = new("GameLift.StartFleetActions");

    public TResult Match<TResult>(Func<TResult> onGameLiftStartFleetActions, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == GameLiftStartFleetActions => onGameLiftStartFleetActions(),
            _ => otherwise(Value)
        };

    public void Match(Action onGameLiftStartFleetActions, Action<string> otherwise)
    {
        if (this == GameLiftStartFleetActions) onGameLiftStartFleetActions();
        else otherwise(Value);
    }
}
