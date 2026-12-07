using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Extensions;
using AmazonGamelift.Core.Models;

namespace AmazonGamelift.Models;

public record VpcTransitConfigurationResponse
{
    /// <summary>
    /// The ID of the Amazon VPC that is connected to the stream group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VpcId")]
    public string? VpcId { get; init; }

    /// <summary>
    /// The IPv4 CIDR blocks in your VPC that the stream group can access.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Ipv4CidrBlocks")]
    public IReadOnlyList<string>? Ipv4CidrBlocks { get; init; }

    /// <summary>
    /// The ID of the Transit Gateway that Amazon GameLift Streams created for this VPC connection. Use this ID when creating your VPC attachment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TransitGatewayId")]
    public string? TransitGatewayId { get; init; }

    /// <summary>
    /// The ARN of the AWS Resource Access Manager resource share for the Transit Gateway. You must accept this resource share before you can create a VPC attachment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TransitGatewayResourceShareArn")]
    public string? TransitGatewayResourceShareArn { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(VpcTransitConfigurationResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return VpcId.ValueEquals(other.VpcId)
            && Ipv4CidrBlocks.ValueEquals(other.Ipv4CidrBlocks)
            && TransitGatewayId.ValueEquals(other.TransitGatewayId)
            && TransitGatewayResourceShareArn.ValueEquals(other.TransitGatewayResourceShareArn)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(VpcId);
        hash.AddValue(Ipv4CidrBlocks);
        hash.AddValue(TransitGatewayId);
        hash.AddValue(TransitGatewayResourceShareArn);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
