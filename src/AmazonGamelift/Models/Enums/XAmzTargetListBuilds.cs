using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListBuilds>))]
public sealed class XAmzTargetListBuilds : OpenStringEnum<XAmzTargetListBuilds>
{
    private XAmzTargetListBuilds(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListBuilds GameLiftListBuilds = new("GameLift.ListBuilds");

    public TResult Match<TResult>(Func<TResult> onGameLiftListBuilds, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == GameLiftListBuilds => onGameLiftListBuilds(),
            _ => otherwise(Value)
        };

    public void Match(Action onGameLiftListBuilds, Action<string> otherwise)
    {
        if (this == GameLiftListBuilds) onGameLiftListBuilds();
        else otherwise(Value);
    }
}
