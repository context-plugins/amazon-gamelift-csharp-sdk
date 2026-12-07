using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Extensions;
using AmazonGamelift.Core.Models;

namespace AmazonGamelift.Models;

public record UpdateGameSessionQueueInput
{
    /// <summary>
    /// A descriptive label that is associated with game session queue. Queue names must be unique within each Region. You can use either the queue ID or ARN value.
    /// </summary>
    [JsonPropertyName("Name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The maximum time, in seconds, that a new game session placement request remains in the queue. When a request exceeds this time, the game session placement changes to a TIMED_OUT status. The minimum value is 10 and the maximum value is 600.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TimeoutInSeconds")]
    public int? TimeoutInSeconds { get; init; }

    /// <summary>
    /// A set of policies that enforce a sliding cap on player latency when processing game sessions placement requests. Use multiple policies to gradually relax the cap over time if Amazon GameLift Servers can't make a placement. Policies are evaluated in order starting with the lowest maximum latency value. When updating policies, provide a complete collection of policies.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PlayerLatencyPolicies")]
    public IReadOnlyList<PlayerLatencyPolicy>? PlayerLatencyPolicies { get; init; }

    /// <summary>
    /// A list of fleets and/or fleet aliases that can be used to fulfill game session placement requests in the queue. Destinations are identified by either a fleet ARN or a fleet alias ARN, and are listed in order of placement preference. When updating this list, provide a complete list of destinations.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Destinations")]
    public IReadOnlyList<GameSessionQueueDestination>? Destinations { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FilterConfiguration")]
    public FilterConfiguration? FilterConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PriorityConfiguration")]
    public PriorityConfiguration? PriorityConfiguration { get; init; }

    /// <summary>
    /// Information to be added to all events that are related to this game session queue.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CustomEventData")]
    public string? CustomEventData { get; init; }

    /// <summary>
    /// An SNS topic ARN that is set up to receive game session placement notifications. See Setting up notifications for game session placement.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NotificationTarget")]
    public string? NotificationTarget { get; init; }

    /// <summary>
    /// Log delivery destinations to add to the queue's log configuration (LogConfiguration).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AddLogDeliveryDestinations")]
    public IReadOnlyList<LogDeliveryDestination>? AddLogDeliveryDestinations { get; init; }

    /// <summary>
    /// Log delivery destinations to remove from the queue's log configuration (LogConfiguration).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RemoveLogDeliveryDestinations")]
    public IReadOnlyList<LogDeliveryDestination>? RemoveLogDeliveryDestinations { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(UpdateGameSessionQueueInput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Name.ValueEquals(other.Name)
            && TimeoutInSeconds.ValueEquals(other.TimeoutInSeconds)
            && PlayerLatencyPolicies.ValueEquals(other.PlayerLatencyPolicies)
            && Destinations.ValueEquals(other.Destinations)
            && FilterConfiguration.ValueEquals(other.FilterConfiguration)
            && PriorityConfiguration.ValueEquals(other.PriorityConfiguration)
            && CustomEventData.ValueEquals(other.CustomEventData)
            && NotificationTarget.ValueEquals(other.NotificationTarget)
            && AddLogDeliveryDestinations.ValueEquals(other.AddLogDeliveryDestinations)
            && RemoveLogDeliveryDestinations.ValueEquals(other.RemoveLogDeliveryDestinations)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Name);
        hash.AddValue(TimeoutInSeconds);
        hash.AddValue(PlayerLatencyPolicies);
        hash.AddValue(Destinations);
        hash.AddValue(FilterConfiguration);
        hash.AddValue(PriorityConfiguration);
        hash.AddValue(CustomEventData);
        hash.AddValue(NotificationTarget);
        hash.AddValue(AddLogDeliveryDestinations);
        hash.AddValue(RemoveLogDeliveryDestinations);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
