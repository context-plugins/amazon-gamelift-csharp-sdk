using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeleteAlias>))]
public sealed class XAmzTargetDeleteAlias : OpenStringEnum<XAmzTargetDeleteAlias>
{
    private XAmzTargetDeleteAlias(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeleteAlias GameLiftDeleteAlias = new("GameLift.DeleteAlias");

    public TResult Match<TResult>(Func<TResult> onGameLiftDeleteAlias, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == GameLiftDeleteAlias => onGameLiftDeleteAlias(),
            _ => otherwise(Value)
        };

    public void Match(Action onGameLiftDeleteAlias, Action<string> otherwise)
    {
        if (this == GameLiftDeleteAlias) onGameLiftDeleteAlias();
        else otherwise(Value);
    }
}
