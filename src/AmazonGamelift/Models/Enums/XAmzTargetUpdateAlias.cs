using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUpdateAlias>))]
public sealed class XAmzTargetUpdateAlias : OpenStringEnum<XAmzTargetUpdateAlias>
{
    private XAmzTargetUpdateAlias(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUpdateAlias GameLiftUpdateAlias = new("GameLift.UpdateAlias");

    public TResult Match<TResult>(Func<TResult> onGameLiftUpdateAlias, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == GameLiftUpdateAlias => onGameLiftUpdateAlias(),
            _ => otherwise(Value)
        };

    public void Match(Action onGameLiftUpdateAlias, Action<string> otherwise)
    {
        if (this == GameLiftUpdateAlias) onGameLiftUpdateAlias();
        else otherwise(Value);
    }
}
