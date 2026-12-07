using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Extensions;
using AmazonGamelift.Core.Models;

namespace AmazonGamelift.Models;

public record StreamgroupsDisassociationsRequest
{
    /// <summary>
    /// A set of applications that you want to disassociate from the stream group. This value is a set of either Amazon Resource Names (ARN) or IDs that uniquely identify application resources. Example ARN: arn:aws:gameliftstreams:us-west-2:111122223333:application/a-9ZY8X7Wv6. Example ID: a-9ZY8X7Wv6.
    /// </summary>
    [JsonPropertyName("ApplicationIdentifiers")]
    public required IReadOnlyList<string> ApplicationIdentifiers
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(StreamgroupsDisassociationsRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ApplicationIdentifiers.ValueEquals(other.ApplicationIdentifiers)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ApplicationIdentifiers);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
