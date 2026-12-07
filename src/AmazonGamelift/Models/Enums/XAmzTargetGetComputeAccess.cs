using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetComputeAccess>))]
public sealed class XAmzTargetGetComputeAccess : OpenStringEnum<XAmzTargetGetComputeAccess>
{
    private XAmzTargetGetComputeAccess(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetComputeAccess GameLiftGetComputeAccess = new("GameLift.GetComputeAccess");

    public TResult Match<TResult>(Func<TResult> onGameLiftGetComputeAccess, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == GameLiftGetComputeAccess => onGameLiftGetComputeAccess(),
            _ => otherwise(Value)
        };

    public void Match(Action onGameLiftGetComputeAccess, Action<string> otherwise)
    {
        if (this == GameLiftGetComputeAccess) onGameLiftGetComputeAccess();
        else otherwise(Value);
    }
}
