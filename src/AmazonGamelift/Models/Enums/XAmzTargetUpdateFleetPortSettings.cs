using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUpdateFleetPortSettings>))]
public sealed class XAmzTargetUpdateFleetPortSettings : OpenStringEnum<XAmzTargetUpdateFleetPortSettings>
{
    private XAmzTargetUpdateFleetPortSettings(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUpdateFleetPortSettings GameLiftUpdateFleetPortSettings = new(
        "GameLift.UpdateFleetPortSettings");

    public TResult Match<TResult>(Func<TResult> onGameLiftUpdateFleetPortSettings, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == GameLiftUpdateFleetPortSettings => onGameLiftUpdateFleetPortSettings(),
            _ => otherwise(Value)
        };

    public void Match(Action onGameLiftUpdateFleetPortSettings, Action<string> otherwise)
    {
        if (this == GameLiftUpdateFleetPortSettings) onGameLiftUpdateFleetPortSettings();
        else otherwise(Value);
    }
}
