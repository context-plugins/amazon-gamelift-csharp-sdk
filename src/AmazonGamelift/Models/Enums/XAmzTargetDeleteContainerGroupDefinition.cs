using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeleteContainerGroupDefinition>))]
public sealed class XAmzTargetDeleteContainerGroupDefinition : OpenStringEnum<XAmzTargetDeleteContainerGroupDefinition>
{
    private XAmzTargetDeleteContainerGroupDefinition(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeleteContainerGroupDefinition GameLiftDeleteContainerGroupDefinition = new(
        "GameLift.DeleteContainerGroupDefinition");

    public TResult Match<TResult>(Func<TResult> onGameLiftDeleteContainerGroupDefinition,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == GameLiftDeleteContainerGroupDefinition => onGameLiftDeleteContainerGroupDefinition(),
            _ => otherwise(Value)
        };

    public void Match(Action onGameLiftDeleteContainerGroupDefinition, Action<string> otherwise)
    {
        if (this == GameLiftDeleteContainerGroupDefinition) onGameLiftDeleteContainerGroupDefinition();
        else otherwise(Value);
    }
}
