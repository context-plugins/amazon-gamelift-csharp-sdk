using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetSuspendGameServerGroup>))]
public sealed class XAmzTargetSuspendGameServerGroup : OpenStringEnum<XAmzTargetSuspendGameServerGroup>
{
    private XAmzTargetSuspendGameServerGroup(string value) : base(value)
    {
    }

    public static readonly XAmzTargetSuspendGameServerGroup GameLiftSuspendGameServerGroup = new(
        "GameLift.SuspendGameServerGroup");

    public TResult Match<TResult>(Func<TResult> onGameLiftSuspendGameServerGroup, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == GameLiftSuspendGameServerGroup => onGameLiftSuspendGameServerGroup(),
            _ => otherwise(Value)
        };

    public void Match(Action onGameLiftSuspendGameServerGroup, Action<string> otherwise)
    {
        if (this == GameLiftSuspendGameServerGroup) onGameLiftSuspendGameServerGroup();
        else otherwise(Value);
    }
}
