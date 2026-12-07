using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

/// <summary>
/// The type of delete to perform. Options include the following: SAFE_DELETE – (default) Terminates the game server group and Amazon EC2 Auto Scaling group only when it has no game servers that are in UTILIZED status. FORCE_DELETE – Terminates the game server group, including all active game servers regardless of their utilization status, and the Amazon EC2 Auto Scaling group. RETAIN – Does a safe delete of the game server group but retains the Amazon EC2 Auto Scaling group as is.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DeleteOption>))]
public sealed class DeleteOption : OpenStringEnum<DeleteOption>
{
    private DeleteOption(string value) : base(value)
    {
    }

    public static readonly DeleteOption SafeDelete = new("SAFE_DELETE");

    public static readonly DeleteOption ForceDelete = new("FORCE_DELETE");

    public static readonly DeleteOption Retain = new("RETAIN");

    public TResult Match<TResult>(Func<TResult> onSafeDelete,
        Func<TResult> onForceDelete,
        Func<TResult> onRetain,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == SafeDelete => onSafeDelete(),
            _ when this == ForceDelete => onForceDelete(),
            _ when this == Retain => onRetain(),
            _ => otherwise(Value)
        };

    public void Match(Action onSafeDelete, Action onForceDelete, Action onRetain, Action<string> otherwise)
    {
        if (this == SafeDelete) onSafeDelete();
        else if (this == ForceDelete) onForceDelete();
        else if (this == Retain) onRetain();
        else otherwise(Value);
    }
}
