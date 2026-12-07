using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Extensions;
using AmazonGamelift.Core.Models;
using AmazonGamelift.Models.Enums;

namespace AmazonGamelift.Models;

public record SuspendGameServerGroupInput
{
    /// <summary>
    /// A unique identifier for the game server group. Use either the name or ARN value.
    /// </summary>
    [JsonPropertyName("GameServerGroupName")]
    public required string GameServerGroupName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The activity to suspend for this game server group.
    /// </summary>
    [JsonPropertyName("SuspendActions")]
    public required IReadOnlyList<SuspendAction> SuspendActions
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(SuspendGameServerGroupInput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return GameServerGroupName.ValueEquals(other.GameServerGroupName)
            && SuspendActions.ValueEquals(other.SuspendActions)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(GameServerGroupName);
        hash.AddValue(SuspendActions);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
