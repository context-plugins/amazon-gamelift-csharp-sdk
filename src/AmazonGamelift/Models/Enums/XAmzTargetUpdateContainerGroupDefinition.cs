using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUpdateContainerGroupDefinition>))]
public sealed class XAmzTargetUpdateContainerGroupDefinition : OpenStringEnum<XAmzTargetUpdateContainerGroupDefinition>
{
    private XAmzTargetUpdateContainerGroupDefinition(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUpdateContainerGroupDefinition GameLiftUpdateContainerGroupDefinition = new(
        "GameLift.UpdateContainerGroupDefinition");

    public TResult Match<TResult>(Func<TResult> onGameLiftUpdateContainerGroupDefinition,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == GameLiftUpdateContainerGroupDefinition => onGameLiftUpdateContainerGroupDefinition(),
            _ => otherwise(Value)
        };

    public void Match(Action onGameLiftUpdateContainerGroupDefinition, Action<string> otherwise)
    {
        if (this == GameLiftUpdateContainerGroupDefinition) onGameLiftUpdateContainerGroupDefinition();
        else otherwise(Value);
    }
}
