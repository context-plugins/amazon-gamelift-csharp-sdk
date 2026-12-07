using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeleteFleetLocations>))]
public sealed class XAmzTargetDeleteFleetLocations : OpenStringEnum<XAmzTargetDeleteFleetLocations>
{
    private XAmzTargetDeleteFleetLocations(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeleteFleetLocations GameLiftDeleteFleetLocations = new(
        "GameLift.DeleteFleetLocations");

    public TResult Match<TResult>(Func<TResult> onGameLiftDeleteFleetLocations, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == GameLiftDeleteFleetLocations => onGameLiftDeleteFleetLocations(),
            _ => otherwise(Value)
        };

    public void Match(Action onGameLiftDeleteFleetLocations, Action<string> otherwise)
    {
        if (this == GameLiftDeleteFleetLocations) onGameLiftDeleteFleetLocations();
        else otherwise(Value);
    }
}
