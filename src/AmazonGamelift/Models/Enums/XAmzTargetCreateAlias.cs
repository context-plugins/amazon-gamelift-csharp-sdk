using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetCreateAlias>))]
public sealed class XAmzTargetCreateAlias : OpenStringEnum<XAmzTargetCreateAlias>
{
    private XAmzTargetCreateAlias(string value) : base(value)
    {
    }

    public static readonly XAmzTargetCreateAlias GameLiftCreateAlias = new("GameLift.CreateAlias");

    public TResult Match<TResult>(Func<TResult> onGameLiftCreateAlias, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == GameLiftCreateAlias => onGameLiftCreateAlias(),
            _ => otherwise(Value)
        };

    public void Match(Action onGameLiftCreateAlias, Action<string> otherwise)
    {
        if (this == GameLiftCreateAlias) onGameLiftCreateAlias();
        else otherwise(Value);
    }
}
