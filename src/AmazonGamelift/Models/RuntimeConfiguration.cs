using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Extensions;
using AmazonGamelift.Core.Models;

namespace AmazonGamelift.Models;

public record RuntimeConfiguration
{
    /// <summary>
    /// A collection of server process configurations that identify what server processes to run on fleet computes.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ServerProcesses")]
    public IReadOnlyList<ServerProcess>? ServerProcesses { get; init; }

    /// <summary>
    /// The number of game sessions in status ACTIVATING to allow on an instance or compute. This setting limits the instance resources that can be used for new game activations at any one time.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MaxConcurrentGameSessionActivations")]
    public int? MaxConcurrentGameSessionActivations { get; init; }

    /// <summary>
    /// The maximum amount of time (in seconds) allowed to launch a new game session and have it report ready to host players. During this time, the game session is in status ACTIVATING. If the game session does not become active before the timeout, it is ended and the game session status is changed to TERMINATED.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GameSessionActivationTimeoutSeconds")]
    public int? GameSessionActivationTimeoutSeconds { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(RuntimeConfiguration? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ServerProcesses.ValueEquals(other.ServerProcesses)
            && MaxConcurrentGameSessionActivations.ValueEquals(other.MaxConcurrentGameSessionActivations)
            && GameSessionActivationTimeoutSeconds.ValueEquals(other.GameSessionActivationTimeoutSeconds)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ServerProcesses);
        hash.AddValue(MaxConcurrentGameSessionActivations);
        hash.AddValue(GameSessionActivationTimeoutSeconds);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
