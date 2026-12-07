using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetCreateFleetLocations>))]
public sealed class XAmzTargetCreateFleetLocations : OpenStringEnum<XAmzTargetCreateFleetLocations>
{
    private XAmzTargetCreateFleetLocations(string value) : base(value)
    {
    }

    public static readonly XAmzTargetCreateFleetLocations GameLiftCreateFleetLocations = new(
        "GameLift.CreateFleetLocations");

    public TResult Match<TResult>(Func<TResult> onGameLiftCreateFleetLocations, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == GameLiftCreateFleetLocations => onGameLiftCreateFleetLocations(),
            _ => otherwise(Value)
        };

    public void Match(Action onGameLiftCreateFleetLocations, Action<string> otherwise)
    {
        if (this == GameLiftCreateFleetLocations) onGameLiftCreateFleetLocations();
        else otherwise(Value);
    }
}
