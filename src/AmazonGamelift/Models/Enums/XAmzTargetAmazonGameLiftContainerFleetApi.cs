using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAmazonGameLiftContainerFleetApi>))]
public sealed class XAmzTargetAmazonGameLiftContainerFleetApi : OpenStringEnum<XAmzTargetAmazonGameLiftContainerFleetApi>
{
    private XAmzTargetAmazonGameLiftContainerFleetApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAmazonGameLiftContainerFleetApi GameLiftCreateContainerFleet = new(
        "GameLift.CreateContainerFleet");

    public TResult Match<TResult>(Func<TResult> onGameLiftCreateContainerFleet, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == GameLiftCreateContainerFleet => onGameLiftCreateContainerFleet(),
            _ => otherwise(Value)
        };

    public void Match(Action onGameLiftCreateContainerFleet, Action<string> otherwise)
    {
        if (this == GameLiftCreateContainerFleet) onGameLiftCreateContainerFleet();
        else otherwise(Value);
    }
}
