using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

/// <summary>
/// The network protocol that these ports support.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ProtocolAmazonGameLiftContainerGroupDefinitionApi>))]
public sealed class ProtocolAmazonGameLiftContainerGroupDefinitionApi : OpenStringEnum<ProtocolAmazonGameLiftContainerGroupDefinitionApi>
{
    private ProtocolAmazonGameLiftContainerGroupDefinitionApi(string value) : base(value)
    {
    }

    public static readonly ProtocolAmazonGameLiftContainerGroupDefinitionApi Tcp = new("TCP");

    public static readonly ProtocolAmazonGameLiftContainerGroupDefinitionApi Udp = new("UDP");

    public TResult Match<TResult>(Func<TResult> onTcp, Func<TResult> onUdp, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Tcp => onTcp(),
            _ when this == Udp => onUdp(),
            _ => otherwise(Value)
        };

    public void Match(Action onTcp, Action onUdp, Action<string> otherwise)
    {
        if (this == Tcp) onTcp();
        else if (this == Udp) onUdp();
        else otherwise(Value);
    }
}
