using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

/// <summary>
/// The type of container group to retrieve port mappings for. GAME_SERVER -- Get port mappings for a game server container group. PER_INSTANCE -- Get port mappings for a per-instance container group.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ContainerGroupTypeDescribeContainerGroupPortMappingsInput>))]
public sealed class ContainerGroupTypeDescribeContainerGroupPortMappingsInput : OpenStringEnum<ContainerGroupTypeDescribeContainerGroupPortMappingsInput>
{
    private ContainerGroupTypeDescribeContainerGroupPortMappingsInput(string value) : base(value)
    {
    }

    public static readonly ContainerGroupTypeDescribeContainerGroupPortMappingsInput GameServer = new("GAME_SERVER");

    public static readonly ContainerGroupTypeDescribeContainerGroupPortMappingsInput PerInstance = new("PER_INSTANCE");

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
