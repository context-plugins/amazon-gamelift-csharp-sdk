using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

/// <summary>
/// Current status of the container group definition resource. Values include: COPYING -- Amazon GameLift Servers is in the process of making copies of all container images that are defined in the group. While in this state, the resource can't be used to create a container fleet. READY -- Amazon GameLift Servers has copied the registry images for all containers that are defined in the group. You can use a container group definition in this status to create a container fleet. FAILED -- Amazon GameLift Servers failed to create a valid container group definition resource. For more details on the caus
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusAmazonGameLiftContainerGroupDefinitionApi>))]
public sealed class StatusAmazonGameLiftContainerGroupDefinitionApi : OpenStringEnum<StatusAmazonGameLiftContainerGroupDefinitionApi>
{
    private StatusAmazonGameLiftContainerGroupDefinitionApi(string value) : base(value)
    {
    }

    public static readonly StatusAmazonGameLiftContainerGroupDefinitionApi Ready = new("READY");

    public static readonly StatusAmazonGameLiftContainerGroupDefinitionApi Copying = new("COPYING");

    public static readonly StatusAmazonGameLiftContainerGroupDefinitionApi Failed = new("FAILED");

    public TResult Match<TResult>(Func<TResult> onReady,
        Func<TResult> onCopying,
        Func<TResult> onFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Ready => onReady(),
            _ when this == Copying => onCopying(),
            _ when this == Failed => onFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onReady, Action onCopying, Action onFailed, Action<string> otherwise)
    {
        if (this == Ready) onReady();
        else if (this == Copying) onCopying();
        else if (this == Failed) onFailed();
        else otherwise(Value);
    }
}
