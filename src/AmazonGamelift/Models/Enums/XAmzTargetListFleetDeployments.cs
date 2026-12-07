using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListFleetDeployments>))]
public sealed class XAmzTargetListFleetDeployments : OpenStringEnum<XAmzTargetListFleetDeployments>
{
    private XAmzTargetListFleetDeployments(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListFleetDeployments GameLiftListFleetDeployments = new(
        "GameLift.ListFleetDeployments");

    public TResult Match<TResult>(Func<TResult> onGameLiftListFleetDeployments, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == GameLiftListFleetDeployments => onGameLiftListFleetDeployments(),
            _ => otherwise(Value)
        };

    public void Match(Action onGameLiftListFleetDeployments, Action<string> otherwise)
    {
        if (this == GameLiftListFleetDeployments) onGameLiftListFleetDeployments();
        else otherwise(Value);
    }
}
