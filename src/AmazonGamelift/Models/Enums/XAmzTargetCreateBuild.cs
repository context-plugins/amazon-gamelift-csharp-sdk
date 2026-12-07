using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetCreateBuild>))]
public sealed class XAmzTargetCreateBuild : OpenStringEnum<XAmzTargetCreateBuild>
{
    private XAmzTargetCreateBuild(string value) : base(value)
    {
    }

    public static readonly XAmzTargetCreateBuild GameLiftCreateBuild = new("GameLift.CreateBuild");

    public TResult Match<TResult>(Func<TResult> onGameLiftCreateBuild, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == GameLiftCreateBuild => onGameLiftCreateBuild(),
            _ => otherwise(Value)
        };

    public void Match(Action onGameLiftCreateBuild, Action<string> otherwise)
    {
        if (this == GameLiftCreateBuild) onGameLiftCreateBuild();
        else otherwise(Value);
    }
}
