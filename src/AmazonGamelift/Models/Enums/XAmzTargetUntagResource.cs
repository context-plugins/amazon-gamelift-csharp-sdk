using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUntagResource>))]
public sealed class XAmzTargetUntagResource : OpenStringEnum<XAmzTargetUntagResource>
{
    private XAmzTargetUntagResource(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUntagResource GameLiftUntagResource = new("GameLift.UntagResource");

    public TResult Match<TResult>(Func<TResult> onGameLiftUntagResource, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == GameLiftUntagResource => onGameLiftUntagResource(),
            _ => otherwise(Value)
        };

    public void Match(Action onGameLiftUntagResource, Action<string> otherwise)
    {
        if (this == GameLiftUntagResource) onGameLiftUntagResource();
        else otherwise(Value);
    }
}
