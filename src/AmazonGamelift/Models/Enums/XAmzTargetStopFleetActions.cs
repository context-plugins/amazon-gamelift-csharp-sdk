using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetStopFleetActions>))]
public sealed class XAmzTargetStopFleetActions : OpenStringEnum<XAmzTargetStopFleetActions>
{
    private XAmzTargetStopFleetActions(string value) : base(value)
    {
    }

    public static readonly XAmzTargetStopFleetActions GameLiftStopFleetActions = new("GameLift.StopFleetActions");

    public TResult Match<TResult>(Func<TResult> onGameLiftStopFleetActions, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == GameLiftStopFleetActions => onGameLiftStopFleetActions(),
            _ => otherwise(Value)
        };

    public void Match(Action onGameLiftStopFleetActions, Action<string> otherwise)
    {
        if (this == GameLiftStopFleetActions) onGameLiftStopFleetActions();
        else otherwise(Value);
    }
}
