using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListFleets>))]
public sealed class XAmzTargetListFleets : OpenStringEnum<XAmzTargetListFleets>
{
    private XAmzTargetListFleets(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListFleets GameLiftListFleets = new("GameLift.ListFleets");

    public TResult Match<TResult>(Func<TResult> onGameLiftListFleets, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == GameLiftListFleets => onGameLiftListFleets(),
            _ => otherwise(Value)
        };

    public void Match(Action onGameLiftListFleets, Action<string> otherwise)
    {
        if (this == GameLiftListFleets) onGameLiftListFleets();
        else otherwise(Value);
    }
}
