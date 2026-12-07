using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Extensions;
using AmazonGamelift.Core.Models;
using AmazonGamelift.Models.Enums;

namespace AmazonGamelift.Models;

public record GameServerGroup
{
    /// <summary>
    /// A developer-defined identifier for the game server group. The name is unique for each Region in each Amazon Web Services account.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GameServerGroupName")]
    public string? GameServerGroupName { get; init; }

    /// <summary>
    /// A generated unique ID for the game server group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GameServerGroupArn")]
    public string? GameServerGroupArn { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) for an IAM role that allows Amazon GameLift Servers to access your Amazon EC2 Auto Scaling groups.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RoleArn")]
    public string? RoleArn { get; init; }

    /// <summary>
    /// The set of Amazon EC2 instance types that Amazon GameLift Servers FleetIQ can use when balancing and automatically scaling instances in the corresponding Auto Scaling group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstanceDefinitions")]
    public IReadOnlyList<InstanceDefinition>? InstanceDefinitions { get; init; }

    /// <summary>
    /// Indicates how Amazon GameLift Servers FleetIQ balances the use of Spot Instances and On-Demand Instances in the game server group. Method options include the following: SPOT_ONLY - Only Spot Instances are used in the game server group. If Spot Instances are unavailable or not viable for game hosting, the game server group provides no hosting capacity until Spot Instances can again be used. Until then, no new instances are started, and the existing nonviable Spot Instances are terminated (after current gameplay ends) and are not replaced. SPOT_PREFERRED - (default value) Spot Instances are used
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BalancingStrategy")]
    public BalancingStrategy? BalancingStrategy { get; init; }

    /// <summary>
    /// A flag that indicates whether instances in the game server group are protected from early termination. Unprotected instances that have active game servers running might be terminated during a scale-down event, causing players to be dropped from the game. Protected instances cannot be terminated while there are active game servers running except in the event of a forced game server group deletion. An exception to this is with Spot Instances, which can be terminated by Amazon Web Services regardless of protection status.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GameServerProtectionPolicy")]
    public GameServerProtectionPolicyGameServerGroup? GameServerProtectionPolicy { get; init; }

    /// <summary>
    /// A generated unique ID for the Amazon EC2 Auto Scaling group that is associated with this game server group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AutoScalingGroupArn")]
    public string? AutoScalingGroupArn { get; init; }

    /// <summary>
    /// The current status of the game server group. Possible statuses include: NEW - Amazon GameLift Servers FleetIQ has validated the CreateGameServerGroup() request. ACTIVATING - Amazon GameLift Servers FleetIQ is setting up a game server group, which includes creating an Auto Scaling group in your Amazon Web Services account. ACTIVE - The game server group has been successfully created. DELETE_SCHEDULED - A request to delete the game server group has been received. DELETING - Amazon GameLift Servers FleetIQ has received a valid DeleteGameServerGroup() request and is processing it. Amazon GameLift
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Status")]
    public StatusGameServerGroup? Status { get; init; }

    /// <summary>
    /// Additional information about the current game server group status. This information might provide additional insight on groups that are in ERROR status.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StatusReason")]
    public string? StatusReason { get; init; }

    /// <summary>
    /// A list of activities that are currently suspended for this game server group. If this property is empty, all activities are occurring.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SuspendedActions")]
    public IReadOnlyList<SuspendedAction>? SuspendedActions { get; init; }

    /// <summary>
    /// A time stamp indicating when this data object was created. Format is a number expressed in Unix time as milliseconds (for example "1469498468.057").
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreationTime")]
    public DateTimeOffset? CreationTime { get; init; }

    /// <summary>
    /// A timestamp that indicates when this game server group was last updated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastUpdatedTime")]
    public DateTimeOffset? LastUpdatedTime { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GameServerGroup? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return GameServerGroupName.ValueEquals(other.GameServerGroupName)
            && GameServerGroupArn.ValueEquals(other.GameServerGroupArn)
            && RoleArn.ValueEquals(other.RoleArn)
            && InstanceDefinitions.ValueEquals(other.InstanceDefinitions)
            && BalancingStrategy.ValueEquals(other.BalancingStrategy)
            && GameServerProtectionPolicy.ValueEquals(other.GameServerProtectionPolicy)
            && AutoScalingGroupArn.ValueEquals(other.AutoScalingGroupArn)
            && Status.ValueEquals(other.Status)
            && StatusReason.ValueEquals(other.StatusReason)
            && SuspendedActions.ValueEquals(other.SuspendedActions)
            && CreationTime.ValueEquals(other.CreationTime)
            && LastUpdatedTime.ValueEquals(other.LastUpdatedTime)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(GameServerGroupName);
        hash.AddValue(GameServerGroupArn);
        hash.AddValue(RoleArn);
        hash.AddValue(InstanceDefinitions);
        hash.AddValue(BalancingStrategy);
        hash.AddValue(GameServerProtectionPolicy);
        hash.AddValue(AutoScalingGroupArn);
        hash.AddValue(Status);
        hash.AddValue(StatusReason);
        hash.AddValue(SuspendedActions);
        hash.AddValue(CreationTime);
        hash.AddValue(LastUpdatedTime);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
