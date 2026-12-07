using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Extensions;
using AmazonGamelift.Core.Models;

namespace AmazonGamelift.Models;

public record ContainerHealthCheck
{
    /// <summary>
    /// A string array that specifies the command that the container runs to determine if it's healthy.
    /// </summary>
    [JsonPropertyName("Command")]
    public required IReadOnlyList<string> Command
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The time period (in seconds) between each health check.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Interval")]
    public int? Interval { get; init; }

    /// <summary>
    /// The number of times to retry a failed health check before flagging the container unhealthy. The first run of the command does not count as a retry.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Retries")]
    public int? Retries { get; init; }

    /// <summary>
    /// The optional grace period (in seconds) to give a container time to bootstrap before the first failed health check counts toward the number of retries.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StartPeriod")]
    public int? StartPeriod { get; init; }

    /// <summary>
    /// The time period (in seconds) to wait for a health check to succeed before counting a failed health check.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Timeout")]
    public int? Timeout { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ContainerHealthCheck? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Command.ValueEquals(other.Command)
            && Interval.ValueEquals(other.Interval)
            && Retries.ValueEquals(other.Retries)
            && StartPeriod.ValueEquals(other.StartPeriod)
            && Timeout.ValueEquals(other.Timeout)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Command);
        hash.AddValue(Interval);
        hash.AddValue(Retries);
        hash.AddValue(StartPeriod);
        hash.AddValue(Timeout);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
