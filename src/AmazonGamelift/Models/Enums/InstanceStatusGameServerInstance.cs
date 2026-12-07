using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

/// <summary>
/// Current status of the game server instance
/// </summary>
[JsonConverter(typeof(StringEnumConverter<InstanceStatusGameServerInstance>))]
public sealed class InstanceStatusGameServerInstance : OpenStringEnum<InstanceStatusGameServerInstance>
{
    private InstanceStatusGameServerInstance(string value) : base(value)
    {
    }

    public static readonly InstanceStatusGameServerInstance Active = new("ACTIVE");

    public static readonly InstanceStatusGameServerInstance Draining = new("DRAINING");

    public static readonly InstanceStatusGameServerInstance SpotTerminating = new("SPOT_TERMINATING");

    public TResult Match<TResult>(Func<TResult> onActive,
        Func<TResult> onDraining,
        Func<TResult> onSpotTerminating,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Active => onActive(),
            _ when this == Draining => onDraining(),
            _ when this == SpotTerminating => onSpotTerminating(),
            _ => otherwise(Value)
        };

    public void Match(Action onActive, Action onDraining, Action onSpotTerminating, Action<string> otherwise)
    {
        if (this == Active) onActive();
        else if (this == Draining) onDraining();
        else if (this == SpotTerminating) onSpotTerminating();
        else otherwise(Value);
    }
}
