using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Extensions;
using AmazonGamelift.Core.Models;
using AmazonGamelift.Models.Enums;

namespace AmazonGamelift.Models;

public record ResumeGameServerGroupInput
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
    /// The activity to resume for this game server group.
    /// </summary>
    [JsonPropertyName("ResumeActions")]
    public required IReadOnlyList<ResumeAction> ResumeActions
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ResumeGameServerGroupInput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return GameServerGroupName.ValueEquals(other.GameServerGroupName)
            && ResumeActions.ValueEquals(other.ResumeActions)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(GameServerGroupName);
        hash.AddValue(ResumeActions);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
