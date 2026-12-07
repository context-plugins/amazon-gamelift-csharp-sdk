using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListContainerFleets>))]
public sealed class XAmzTargetListContainerFleets : OpenStringEnum<XAmzTargetListContainerFleets>
{
    private XAmzTargetListContainerFleets(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListContainerFleets GameLiftListContainerFleets = new(
        "GameLift.ListContainerFleets");

    public TResult Match<TResult>(Func<TResult> onGameLiftListContainerFleets, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == GameLiftListContainerFleets => onGameLiftListContainerFleets(),
            _ => otherwise(Value)
        };

    public void Match(Action onGameLiftListContainerFleets, Action<string> otherwise)
    {
        if (this == GameLiftListContainerFleets) onGameLiftListContainerFleets();
        else otherwise(Value);
    }
}
