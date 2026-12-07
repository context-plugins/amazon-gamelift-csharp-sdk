using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListAliases>))]
public sealed class XAmzTargetListAliases : OpenStringEnum<XAmzTargetListAliases>
{
    private XAmzTargetListAliases(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListAliases GameLiftListAliases = new("GameLift.ListAliases");

    public TResult Match<TResult>(Func<TResult> onGameLiftListAliases, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == GameLiftListAliases => onGameLiftListAliases(),
            _ => otherwise(Value)
        };

    public void Match(Action onGameLiftListAliases, Action<string> otherwise)
    {
        if (this == GameLiftListAliases) onGameLiftListAliases();
        else otherwise(Value);
    }
}
