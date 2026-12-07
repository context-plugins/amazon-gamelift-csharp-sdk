using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUpdateBuild>))]
public sealed class XAmzTargetUpdateBuild : OpenStringEnum<XAmzTargetUpdateBuild>
{
    private XAmzTargetUpdateBuild(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUpdateBuild GameLiftUpdateBuild = new("GameLift.UpdateBuild");

    public TResult Match<TResult>(Func<TResult> onGameLiftUpdateBuild, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == GameLiftUpdateBuild => onGameLiftUpdateBuild(),
            _ => otherwise(Value)
        };

    public void Match(Action onGameLiftUpdateBuild, Action<string> otherwise)
    {
        if (this == GameLiftUpdateBuild) onGameLiftUpdateBuild();
        else otherwise(Value);
    }
}
