using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUpdateFleetAttributes>))]
public sealed class XAmzTargetUpdateFleetAttributes : OpenStringEnum<XAmzTargetUpdateFleetAttributes>
{
    private XAmzTargetUpdateFleetAttributes(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUpdateFleetAttributes GameLiftUpdateFleetAttributes = new(
        "GameLift.UpdateFleetAttributes");

    public TResult Match<TResult>(Func<TResult> onGameLiftUpdateFleetAttributes, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == GameLiftUpdateFleetAttributes => onGameLiftUpdateFleetAttributes(),
            _ => otherwise(Value)
        };

    public void Match(Action onGameLiftUpdateFleetAttributes, Action<string> otherwise)
    {
        if (this == GameLiftUpdateFleetAttributes) onGameLiftUpdateFleetAttributes();
        else otherwise(Value);
    }
}
