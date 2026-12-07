using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListTagsForResource>))]
public sealed class XAmzTargetListTagsForResource : OpenStringEnum<XAmzTargetListTagsForResource>
{
    private XAmzTargetListTagsForResource(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListTagsForResource GameLiftListTagsForResource = new(
        "GameLift.ListTagsForResource");

    public TResult Match<TResult>(Func<TResult> onGameLiftListTagsForResource, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == GameLiftListTagsForResource => onGameLiftListTagsForResource(),
            _ => otherwise(Value)
        };

    public void Match(Action onGameLiftListTagsForResource, Action<string> otherwise)
    {
        if (this == GameLiftListTagsForResource) onGameLiftListTagsForResource();
        else otherwise(Value);
    }
}
