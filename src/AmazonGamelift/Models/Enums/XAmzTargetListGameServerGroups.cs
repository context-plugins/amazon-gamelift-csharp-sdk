using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListGameServerGroups>))]
public sealed class XAmzTargetListGameServerGroups : OpenStringEnum<XAmzTargetListGameServerGroups>
{
    private XAmzTargetListGameServerGroups(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListGameServerGroups GameLiftListGameServerGroups = new(
        "GameLift.ListGameServerGroups");

    public TResult Match<TResult>(Func<TResult> onGameLiftListGameServerGroups, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == GameLiftListGameServerGroups => onGameLiftListGameServerGroups(),
            _ => otherwise(Value)
        };

    public void Match(Action onGameLiftListGameServerGroups, Action<string> otherwise)
    {
        if (this == GameLiftListGameServerGroups) onGameLiftListGameServerGroups();
        else otherwise(Value);
    }
}
