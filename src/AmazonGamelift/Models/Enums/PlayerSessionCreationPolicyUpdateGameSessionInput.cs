using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

/// <summary>
/// A policy that determines whether the game session is accepting new players.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<PlayerSessionCreationPolicyUpdateGameSessionInput>))]
public sealed class PlayerSessionCreationPolicyUpdateGameSessionInput : OpenStringEnum<PlayerSessionCreationPolicyUpdateGameSessionInput>
{
    private PlayerSessionCreationPolicyUpdateGameSessionInput(string value) : base(value)
    {
    }

    public static readonly PlayerSessionCreationPolicyUpdateGameSessionInput AcceptAll = new("ACCEPT_ALL");

    public static readonly PlayerSessionCreationPolicyUpdateGameSessionInput DenyAll = new("DENY_ALL");

    public TResult Match<TResult>(Func<TResult> onAcceptAll,
        Func<TResult> onDenyAll,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AcceptAll => onAcceptAll(),
            _ when this == DenyAll => onDenyAll(),
            _ => otherwise(Value)
        };

    public void Match(Action onAcceptAll, Action onDenyAll, Action<string> otherwise)
    {
        if (this == AcceptAll) onAcceptAll();
        else if (this == DenyAll) onDenyAll();
        else otherwise(Value);
    }
}
