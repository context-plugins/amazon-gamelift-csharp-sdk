using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetComputeAuthToken>))]
public sealed class XAmzTargetGetComputeAuthToken : OpenStringEnum<XAmzTargetGetComputeAuthToken>
{
    private XAmzTargetGetComputeAuthToken(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetComputeAuthToken GameLiftGetComputeAuthToken = new(
        "GameLift.GetComputeAuthToken");

    public TResult Match<TResult>(Func<TResult> onGameLiftGetComputeAuthToken, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == GameLiftGetComputeAuthToken => onGameLiftGetComputeAuthToken(),
            _ => otherwise(Value)
        };

    public void Match(Action onGameLiftGetComputeAuthToken, Action<string> otherwise)
    {
        if (this == GameLiftGetComputeAuthToken) onGameLiftGetComputeAuthToken();
        else otherwise(Value);
    }
}
