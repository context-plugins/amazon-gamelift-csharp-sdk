using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetRequestUploadCredentials>))]
public sealed class XAmzTargetRequestUploadCredentials : OpenStringEnum<XAmzTargetRequestUploadCredentials>
{
    private XAmzTargetRequestUploadCredentials(string value) : base(value)
    {
    }

    public static readonly XAmzTargetRequestUploadCredentials GameLiftRequestUploadCredentials = new(
        "GameLift.RequestUploadCredentials");

    public TResult Match<TResult>(Func<TResult> onGameLiftRequestUploadCredentials, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == GameLiftRequestUploadCredentials => onGameLiftRequestUploadCredentials(),
            _ => otherwise(Value)
        };

    public void Match(Action onGameLiftRequestUploadCredentials, Action<string> otherwise)
    {
        if (this == GameLiftRequestUploadCredentials) onGameLiftRequestUploadCredentials();
        else otherwise(Value);
    }
}
