using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<RemoveAttributeAmazonGameLiftContainerGroupDefinitionApi>))]
public sealed class RemoveAttributeAmazonGameLiftContainerGroupDefinitionApi : OpenStringEnum<RemoveAttributeAmazonGameLiftContainerGroupDefinitionApi>
{
    private RemoveAttributeAmazonGameLiftContainerGroupDefinitionApi(string value) : base(value)
    {
    }

    public static readonly RemoveAttributeAmazonGameLiftContainerGroupDefinitionApi TotalVcpuLimit = new(
        "TOTAL_VCPU_LIMIT");

    public TResult Match<TResult>(Func<TResult> onTotalVcpuLimit, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == TotalVcpuLimit => onTotalVcpuLimit(),
            _ => otherwise(Value)
        };

    public void Match(Action onTotalVcpuLimit, Action<string> otherwise)
    {
        if (this == TotalVcpuLimit) onTotalVcpuLimit();
        else otherwise(Value);
    }
}
