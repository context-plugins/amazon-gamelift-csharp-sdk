using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeleteGameServerGroup>))]
public sealed class XAmzTargetDeleteGameServerGroup : OpenStringEnum<XAmzTargetDeleteGameServerGroup>
{
    private XAmzTargetDeleteGameServerGroup(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeleteGameServerGroup GameLiftDeleteGameServerGroup = new(
        "GameLift.DeleteGameServerGroup");

    public TResult Match<TResult>(Func<TResult> onGameLiftDeleteGameServerGroup, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == GameLiftDeleteGameServerGroup => onGameLiftDeleteGameServerGroup(),
            _ => otherwise(Value)
        };

    public void Match(Action onGameLiftDeleteGameServerGroup, Action<string> otherwise)
    {
        if (this == GameLiftDeleteGameServerGroup) onGameLiftDeleteGameServerGroup();
        else otherwise(Value);
    }
}
