using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListContainerGroupDefinitionVersions>))]
public sealed class XAmzTargetListContainerGroupDefinitionVersions : OpenStringEnum<XAmzTargetListContainerGroupDefinitionVersions>
{
    private XAmzTargetListContainerGroupDefinitionVersions(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListContainerGroupDefinitionVersions GameLiftListContainerGroupDefinitionVersions = new(
        "GameLift.ListContainerGroupDefinitionVersions");

    public TResult Match<TResult>(Func<TResult> onGameLiftListContainerGroupDefinitionVersions,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                GameLiftListContainerGroupDefinitionVersions => onGameLiftListContainerGroupDefinitionVersions(),
            _ => otherwise(Value)
        };

    public void Match(Action onGameLiftListContainerGroupDefinitionVersions, Action<string> otherwise)
    {
        if (this == GameLiftListContainerGroupDefinitionVersions) onGameLiftListContainerGroupDefinitionVersions();
        else otherwise(Value);
    }
}
