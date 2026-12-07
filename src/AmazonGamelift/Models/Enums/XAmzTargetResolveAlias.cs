using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetResolveAlias>))]
public sealed class XAmzTargetResolveAlias : OpenStringEnum<XAmzTargetResolveAlias>
{
    private XAmzTargetResolveAlias(string value) : base(value)
    {
    }

    public static readonly XAmzTargetResolveAlias GameLiftResolveAlias = new("GameLift.ResolveAlias");

    public TResult Match<TResult>(Func<TResult> onGameLiftResolveAlias, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == GameLiftResolveAlias => onGameLiftResolveAlias(),
            _ => otherwise(Value)
        };

    public void Match(Action onGameLiftResolveAlias, Action<string> otherwise)
    {
        if (this == GameLiftResolveAlias) onGameLiftResolveAlias();
        else otherwise(Value);
    }
}
