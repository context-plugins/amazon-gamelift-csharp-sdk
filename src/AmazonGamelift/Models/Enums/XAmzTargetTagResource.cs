using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetTagResource>))]
public sealed class XAmzTargetTagResource : OpenStringEnum<XAmzTargetTagResource>
{
    private XAmzTargetTagResource(string value) : base(value)
    {
    }

    public static readonly XAmzTargetTagResource GameLiftTagResource = new("GameLift.TagResource");

    public TResult Match<TResult>(Func<TResult> onGameLiftTagResource, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == GameLiftTagResource => onGameLiftTagResource(),
            _ => otherwise(Value)
        };

    public void Match(Action onGameLiftTagResource, Action<string> otherwise)
    {
        if (this == GameLiftTagResource) onGameLiftTagResource();
        else otherwise(Value);
    }
}
