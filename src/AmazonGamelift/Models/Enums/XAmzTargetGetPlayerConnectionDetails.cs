using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetPlayerConnectionDetails>))]
public sealed class XAmzTargetGetPlayerConnectionDetails : OpenStringEnum<XAmzTargetGetPlayerConnectionDetails>
{
    private XAmzTargetGetPlayerConnectionDetails(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetPlayerConnectionDetails GameLiftGetPlayerConnectionDetails = new(
        "GameLift.GetPlayerConnectionDetails");

    public TResult Match<TResult>(Func<TResult> onGameLiftGetPlayerConnectionDetails,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == GameLiftGetPlayerConnectionDetails => onGameLiftGetPlayerConnectionDetails(),
            _ => otherwise(Value)
        };

    public void Match(Action onGameLiftGetPlayerConnectionDetails, Action<string> otherwise)
    {
        if (this == GameLiftGetPlayerConnectionDetails) onGameLiftGetPlayerConnectionDetails();
        else otherwise(Value);
    }
}
