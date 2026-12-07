using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Extensions;
using AmazonGamelift.Core.Models;

namespace AmazonGamelift.Models;

public record GetComputeAccessOutput
{
    /// <summary>
    /// The ID of the fleet that holds the compute resource to be accessed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FleetId")]
    public string? FleetId { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) that is assigned to a Amazon GameLift Servers fleet resource and uniquely identifies it. ARNs are unique across all Regions. Format is arn:aws:gamelift:::fleet/fleet-a1234567-b8c9-0d1e-2fa3-b45c6d7e8912.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FleetArn")]
    public string? FleetArn { get; init; }

    /// <summary>
    /// The identifier of the compute resource to be accessed. This value might be either a compute name or an instance ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ComputeName")]
    public string? ComputeName { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) that is assigned to an Amazon GameLift Servers compute resource and uniquely identifies it. ARNs are unique across all Regions. Format is arn:aws:gamelift:::compute/compute-a1234567-b8c9-0d1e-2fa3-b45c6d7e8912.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ComputeArn")]
    public string? ComputeArn { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Credentials")]
    public AwsCredentials? Credentials { get; init; }

    /// <summary>
    /// The instance ID where the compute resource is running.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Target")]
    public string? Target { get; init; }

    /// <summary>
    /// For a managed container fleet, a list of containers on the compute. Use the container runtime ID with Docker commands to connect to a specific container.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ContainerIdentifiers")]
    public IReadOnlyList<ContainerIdentifier>? ContainerIdentifiers { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GetComputeAccessOutput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return FleetId.ValueEquals(other.FleetId)
            && FleetArn.ValueEquals(other.FleetArn)
            && ComputeName.ValueEquals(other.ComputeName)
            && ComputeArn.ValueEquals(other.ComputeArn)
            && Credentials.ValueEquals(other.Credentials)
            && Target.ValueEquals(other.Target)
            && ContainerIdentifiers.ValueEquals(other.ContainerIdentifiers)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(FleetId);
        hash.AddValue(FleetArn);
        hash.AddValue(ComputeName);
        hash.AddValue(ComputeArn);
        hash.AddValue(Credentials);
        hash.AddValue(Target);
        hash.AddValue(ContainerIdentifiers);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
