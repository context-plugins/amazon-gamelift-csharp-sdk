using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetResumeGameServerGroup>))]
public sealed class XAmzTargetResumeGameServerGroup : OpenStringEnum<XAmzTargetResumeGameServerGroup>
{
    private XAmzTargetResumeGameServerGroup(string value) : base(value)
    {
    }

    public static readonly XAmzTargetResumeGameServerGroup GameLiftResumeGameServerGroup = new(
        "GameLift.ResumeGameServerGroup");

    public TResult Match<TResult>(Func<TResult> onGameLiftResumeGameServerGroup, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == GameLiftResumeGameServerGroup => onGameLiftResumeGameServerGroup(),
            _ => otherwise(Value)
        };

    public void Match(Action onGameLiftResumeGameServerGroup, Action<string> otherwise)
    {
        if (this == GameLiftResumeGameServerGroup) onGameLiftResumeGameServerGroup();
        else otherwise(Value);
    }
}
