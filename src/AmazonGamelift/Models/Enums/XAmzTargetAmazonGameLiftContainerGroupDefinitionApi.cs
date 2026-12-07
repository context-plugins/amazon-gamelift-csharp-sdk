using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAmazonGameLiftContainerGroupDefinitionApi>))]
public sealed class XAmzTargetAmazonGameLiftContainerGroupDefinitionApi : OpenStringEnum<XAmzTargetAmazonGameLiftContainerGroupDefinitionApi>
{
    private XAmzTargetAmazonGameLiftContainerGroupDefinitionApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAmazonGameLiftContainerGroupDefinitionApi GameLiftCreateContainerGroupDefinition = new(
        "GameLift.CreateContainerGroupDefinition");

    public TResult Match<TResult>(Func<TResult> onGameLiftCreateContainerGroupDefinition,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == GameLiftCreateContainerGroupDefinition => onGameLiftCreateContainerGroupDefinition(),
            _ => otherwise(Value)
        };

    public void Match(Action onGameLiftCreateContainerGroupDefinition, Action<string> otherwise)
    {
        if (this == GameLiftCreateContainerGroupDefinition) onGameLiftCreateContainerGroupDefinition();
        else otherwise(Value);
    }
}
