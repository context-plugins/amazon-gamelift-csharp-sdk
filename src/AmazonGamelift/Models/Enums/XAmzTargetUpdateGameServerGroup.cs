using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUpdateGameServerGroup>))]
public sealed class XAmzTargetUpdateGameServerGroup : OpenStringEnum<XAmzTargetUpdateGameServerGroup>
{
    private XAmzTargetUpdateGameServerGroup(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUpdateGameServerGroup GameLiftUpdateGameServerGroup = new(
        "GameLift.UpdateGameServerGroup");

    public TResult Match<TResult>(Func<TResult> onGameLiftUpdateGameServerGroup, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == GameLiftUpdateGameServerGroup => onGameLiftUpdateGameServerGroup(),
            _ => otherwise(Value)
        };

    public void Match(Action onGameLiftUpdateGameServerGroup, Action<string> otherwise)
    {
        if (this == GameLiftUpdateGameServerGroup) onGameLiftUpdateGameServerGroup();
        else otherwise(Value);
    }
}
