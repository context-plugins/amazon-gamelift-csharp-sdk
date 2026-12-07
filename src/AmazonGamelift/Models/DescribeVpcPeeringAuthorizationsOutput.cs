using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Extensions;
using AmazonGamelift.Core.Models;

namespace AmazonGamelift.Models;

public record DescribeVpcPeeringAuthorizationsOutput
{
    /// <summary>
    /// A collection of objects that describe all valid VPC peering operations for the current Amazon Web Services account.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VpcPeeringAuthorizations")]
    public IReadOnlyList<VpcPeeringAuthorization>? VpcPeeringAuthorizations { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DescribeVpcPeeringAuthorizationsOutput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return VpcPeeringAuthorizations.ValueEquals(other.VpcPeeringAuthorizations)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(VpcPeeringAuthorizations);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
