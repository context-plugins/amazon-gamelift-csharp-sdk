using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetCreateLocation>))]
public sealed class XAmzTargetCreateLocation : OpenStringEnum<XAmzTargetCreateLocation>
{
    private XAmzTargetCreateLocation(string value) : base(value)
    {
    }

    public static readonly XAmzTargetCreateLocation GameLiftCreateLocation = new("GameLift.CreateLocation");

    public TResult Match<TResult>(Func<TResult> onGameLiftCreateLocation, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == GameLiftCreateLocation => onGameLiftCreateLocation(),
            _ => otherwise(Value)
        };

    public void Match(Action onGameLiftCreateLocation, Action<string> otherwise)
    {
        if (this == GameLiftCreateLocation) onGameLiftCreateLocation();
        else otherwise(Value);
    }
}
