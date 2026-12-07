using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

/// <summary>
/// The type of container group to retrieve. Container group type determines how Amazon GameLift Servers deploys the container group on each fleet instance.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ContainerGroupTypeListContainerGroupDefinitionsInput>))]
public sealed class ContainerGroupTypeListContainerGroupDefinitionsInput : OpenStringEnum<ContainerGroupTypeListContainerGroupDefinitionsInput>
{
    private ContainerGroupTypeListContainerGroupDefinitionsInput(string value) : base(value)
    {
    }

    public static readonly ContainerGroupTypeListContainerGroupDefinitionsInput GameServer = new("GAME_SERVER");

    public static readonly ContainerGroupTypeListContainerGroupDefinitionsInput PerInstance = new("PER_INSTANCE");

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
