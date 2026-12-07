using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetGameSessionLogUrl>))]
public sealed class XAmzTargetGetGameSessionLogUrl : OpenStringEnum<XAmzTargetGetGameSessionLogUrl>
{
    private XAmzTargetGetGameSessionLogUrl(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetGameSessionLogUrl GameLiftGetGameSessionLogUrl = new(
        "GameLift.GetGameSessionLogUrl");

    public TResult Match<TResult>(Func<TResult> onGameLiftGetGameSessionLogUrl, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == GameLiftGetGameSessionLogUrl => onGameLiftGetGameSessionLogUrl(),
            _ => otherwise(Value)
        };

    public void Match(Action onGameLiftGetGameSessionLogUrl, Action<string> otherwise)
    {
        if (this == GameLiftGetGameSessionLogUrl) onGameLiftGetGameSessionLogUrl();
        else otherwise(Value);
    }
}
