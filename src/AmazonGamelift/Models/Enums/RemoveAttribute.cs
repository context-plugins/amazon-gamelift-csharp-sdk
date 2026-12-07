using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<RemoveAttribute>))]
public sealed class RemoveAttribute : OpenStringEnum<RemoveAttribute>
{
    private RemoveAttribute(string value) : base(value)
    {
    }

    public static readonly RemoveAttribute PerInstanceContainerGroupDefinition = new(
        "PER_INSTANCE_CONTAINER_GROUP_DEFINITION");

    public TResult Match<TResult>(Func<TResult> onPerInstanceContainerGroupDefinition,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == PerInstanceContainerGroupDefinition => onPerInstanceContainerGroupDefinition(),
            _ => otherwise(Value)
        };

    public void Match(Action onPerInstanceContainerGroupDefinition, Action<string> otherwise)
    {
        if (this == PerInstanceContainerGroupDefinition) onPerInstanceContainerGroupDefinition();
        else otherwise(Value);
    }
}
