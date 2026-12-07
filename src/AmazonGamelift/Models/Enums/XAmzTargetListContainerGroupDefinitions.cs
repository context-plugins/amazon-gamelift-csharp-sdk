using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListContainerGroupDefinitions>))]
public sealed class XAmzTargetListContainerGroupDefinitions : OpenStringEnum<XAmzTargetListContainerGroupDefinitions>
{
    private XAmzTargetListContainerGroupDefinitions(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListContainerGroupDefinitions GameLiftListContainerGroupDefinitions = new(
        "GameLift.ListContainerGroupDefinitions");

    public TResult Match<TResult>(Func<TResult> onGameLiftListContainerGroupDefinitions,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == GameLiftListContainerGroupDefinitions => onGameLiftListContainerGroupDefinitions(),
            _ => otherwise(Value)
        };

    public void Match(Action onGameLiftListContainerGroupDefinitions, Action<string> otherwise)
    {
        if (this == GameLiftListContainerGroupDefinitions) onGameLiftListContainerGroupDefinitions();
        else otherwise(Value);
    }
}
