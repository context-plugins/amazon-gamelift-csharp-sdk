using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

/// <summary>
/// Instructions for how to proceed if placement fails in every location on the priority override list. Valid strategies include: DEFAULT_AFTER_SINGLE_PASS -- After attempting to place a new game session in every location on the priority override list, try to place a game session in queue's other locations. This is the default behavior. NONE -- Limit placements to locations on the priority override list only.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<PlacementFallbackStrategy>))]
public sealed class PlacementFallbackStrategy : OpenStringEnum<PlacementFallbackStrategy>
{
    private PlacementFallbackStrategy(string value) : base(value)
    {
    }

    public static readonly PlacementFallbackStrategy DefaultAfterSinglePass = new("DEFAULT_AFTER_SINGLE_PASS");

    public static readonly PlacementFallbackStrategy None = new("NONE");

    public TResult Match<TResult>(Func<TResult> onDefaultAfterSinglePass,
        Func<TResult> onNone,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == DefaultAfterSinglePass => onDefaultAfterSinglePass(),
            _ when this == None => onNone(),
            _ => otherwise(Value)
        };

    public void Match(Action onDefaultAfterSinglePass, Action onNone, Action<string> otherwise)
    {
        if (this == DefaultAfterSinglePass) onDefaultAfterSinglePass();
        else if (this == None) onNone();
        else otherwise(Value);
    }
}
