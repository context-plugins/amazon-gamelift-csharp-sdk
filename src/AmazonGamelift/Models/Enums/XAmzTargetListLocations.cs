using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListLocations>))]
public sealed class XAmzTargetListLocations : OpenStringEnum<XAmzTargetListLocations>
{
    private XAmzTargetListLocations(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListLocations GameLiftListLocations = new("GameLift.ListLocations");

    public TResult Match<TResult>(Func<TResult> onGameLiftListLocations, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == GameLiftListLocations => onGameLiftListLocations(),
            _ => otherwise(Value)
        };

    public void Match(Action onGameLiftListLocations, Action<string> otherwise)
    {
        if (this == GameLiftListLocations) onGameLiftListLocations();
        else otherwise(Value);
    }
}
