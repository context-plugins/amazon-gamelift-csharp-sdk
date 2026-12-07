using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

/// <summary>
/// The network protocol for the port mapping. Valid values are TCP or UDP.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ProtocolContainerPortMapping>))]
public sealed class ProtocolContainerPortMapping : OpenStringEnum<ProtocolContainerPortMapping>
{
    private ProtocolContainerPortMapping(string value) : base(value)
    {
    }

    public static readonly ProtocolContainerPortMapping Tcp = new("TCP");

    public static readonly ProtocolContainerPortMapping Udp = new("UDP");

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
