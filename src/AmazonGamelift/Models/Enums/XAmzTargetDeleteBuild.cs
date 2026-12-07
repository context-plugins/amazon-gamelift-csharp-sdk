using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeleteBuild>))]
public sealed class XAmzTargetDeleteBuild : OpenStringEnum<XAmzTargetDeleteBuild>
{
    private XAmzTargetDeleteBuild(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeleteBuild GameLiftDeleteBuild = new("GameLift.DeleteBuild");

    public TResult Match<TResult>(Func<TResult> onGameLiftDeleteBuild, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == GameLiftDeleteBuild => onGameLiftDeleteBuild(),
            _ => otherwise(Value)
        };

    public void Match(Action onGameLiftDeleteBuild, Action<string> otherwise)
    {
        if (this == GameLiftDeleteBuild) onGameLiftDeleteBuild();
        else otherwise(Value);
    }
}
