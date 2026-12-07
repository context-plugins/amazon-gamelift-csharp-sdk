using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeleteLocation>))]
public sealed class XAmzTargetDeleteLocation : OpenStringEnum<XAmzTargetDeleteLocation>
{
    private XAmzTargetDeleteLocation(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeleteLocation GameLiftDeleteLocation = new("GameLift.DeleteLocation");

    public TResult Match<TResult>(Func<TResult> onGameLiftDeleteLocation, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == GameLiftDeleteLocation => onGameLiftDeleteLocation(),
            _ => otherwise(Value)
        };

    public void Match(Action onGameLiftDeleteLocation, Action<string> otherwise)
    {
        if (this == GameLiftDeleteLocation) onGameLiftDeleteLocation();
        else otherwise(Value);
    }
}
