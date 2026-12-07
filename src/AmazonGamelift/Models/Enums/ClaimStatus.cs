using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

/// <summary>
/// Indicates when an available game server has been reserved for gameplay but has not yet started hosting a game. Once it is claimed, the game server remains in CLAIMED status for a maximum of one minute. During this time, game clients connect to the game server to start the game and trigger the game server to update its utilization status. After one minute, the game server claim status reverts to null.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ClaimStatus>))]
public sealed class ClaimStatus : OpenStringEnum<ClaimStatus>
{
    private ClaimStatus(string value) : base(value)
    {
    }

    public static readonly ClaimStatus Claimed = new("CLAIMED");

    public TResult Match<TResult>(Func<TResult> onClaimed, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Claimed => onClaimed(),
            _ => otherwise(Value)
        };

    public void Match(Action onClaimed, Action<string> otherwise)
    {
        if (this == Claimed) onClaimed();
        else otherwise(Value);
    }
}
