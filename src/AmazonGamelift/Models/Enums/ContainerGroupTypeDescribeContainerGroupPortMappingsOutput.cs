using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

/// <summary>
/// The type of container group that was specified in the request. Valid values are GAME_SERVER or PER_INSTANCE.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ContainerGroupTypeDescribeContainerGroupPortMappingsOutput>))]
public sealed class ContainerGroupTypeDescribeContainerGroupPortMappingsOutput : OpenStringEnum<ContainerGroupTypeDescribeContainerGroupPortMappingsOutput>
{
    private ContainerGroupTypeDescribeContainerGroupPortMappingsOutput(string value) : base(value)
    {
    }

    public static readonly ContainerGroupTypeDescribeContainerGroupPortMappingsOutput GameServer = new("GAME_SERVER");

    public static readonly ContainerGroupTypeDescribeContainerGroupPortMappingsOutput PerInstance = new("PER_INSTANCE");

    public TResult Match<TResult>(Func<TResult> onGameServer,
        Func<TResult> onPerInstance,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == GameServer => onGameServer(),
            _ when this == PerInstance => onPerInstance(),
            _ => otherwise(Value)
        };

    public void Match(Action onGameServer, Action onPerInstance, Action<string> otherwise)
    {
        if (this == GameServer) onGameServer();
        else if (this == PerInstance) onPerInstance();
        else otherwise(Value);
    }
}
