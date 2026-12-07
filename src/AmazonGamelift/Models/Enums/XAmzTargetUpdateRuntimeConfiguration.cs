using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUpdateRuntimeConfiguration>))]
public sealed class XAmzTargetUpdateRuntimeConfiguration : OpenStringEnum<XAmzTargetUpdateRuntimeConfiguration>
{
    private XAmzTargetUpdateRuntimeConfiguration(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUpdateRuntimeConfiguration GameLiftUpdateRuntimeConfiguration = new(
        "GameLift.UpdateRuntimeConfiguration");

    public TResult Match<TResult>(Func<TResult> onGameLiftUpdateRuntimeConfiguration,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == GameLiftUpdateRuntimeConfiguration => onGameLiftUpdateRuntimeConfiguration(),
            _ => otherwise(Value)
        };

    public void Match(Action onGameLiftUpdateRuntimeConfiguration, Action<string> otherwise)
    {
        if (this == GameLiftUpdateRuntimeConfiguration) onGameLiftUpdateRuntimeConfiguration();
        else otherwise(Value);
    }
}
