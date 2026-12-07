using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetCreateGameServerGroup>))]
public sealed class XAmzTargetCreateGameServerGroup : OpenStringEnum<XAmzTargetCreateGameServerGroup>
{
    private XAmzTargetCreateGameServerGroup(string value) : base(value)
    {
    }

    public static readonly XAmzTargetCreateGameServerGroup GameLiftCreateGameServerGroup = new(
        "GameLift.CreateGameServerGroup");

    public TResult Match<TResult>(Func<TResult> onGameLiftCreateGameServerGroup, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == GameLiftCreateGameServerGroup => onGameLiftCreateGameServerGroup(),
            _ => otherwise(Value)
        };

    public void Match(Action onGameLiftCreateGameServerGroup, Action<string> otherwise)
    {
        if (this == GameLiftCreateGameServerGroup) onGameLiftCreateGameServerGroup();
        else otherwise(Value);
    }
}
