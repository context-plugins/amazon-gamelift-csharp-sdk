using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeBuild>))]
public sealed class XAmzTargetDescribeBuild : OpenStringEnum<XAmzTargetDescribeBuild>
{
    private XAmzTargetDescribeBuild(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeBuild GameLiftDescribeBuild = new("GameLift.DescribeBuild");

    public TResult Match<TResult>(Func<TResult> onGameLiftDescribeBuild, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == GameLiftDescribeBuild => onGameLiftDescribeBuild(),
            _ => otherwise(Value)
        };

    public void Match(Action onGameLiftDescribeBuild, Action<string> otherwise)
    {
        if (this == GameLiftDescribeBuild) onGameLiftDescribeBuild();
        else otherwise(Value);
    }
}
