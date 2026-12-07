using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListGameServers>))]
public sealed class XAmzTargetListGameServers : OpenStringEnum<XAmzTargetListGameServers>
{
    private XAmzTargetListGameServers(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListGameServers GameLiftListGameServers = new("GameLift.ListGameServers");

    public TResult Match<TResult>(Func<TResult> onGameLiftListGameServers, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == GameLiftListGameServers => onGameLiftListGameServers(),
            _ => otherwise(Value)
        };

    public void Match(Action onGameLiftListGameServers, Action<string> otherwise)
    {
        if (this == GameLiftListGameServers) onGameLiftListGameServers();
        else otherwise(Value);
    }
}
